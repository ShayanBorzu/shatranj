using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Chess.Web.Models;

namespace Chess.Web.Infrastructure;

public interface IUserStore
{
    Task<UserAccount?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> TryCreateAsync(UserAccount user, CancellationToken ct = default);
    Task UpdateAsync(UserAccount user, CancellationToken ct = default);
    Task<IReadOnlyList<UserAccount>> ListAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<UserProfileDto>> GetLeaderboardAsync(string sortBy = "elo", int limit = 50, CancellationToken ct = default);
}

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, UserAccount> _byId = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _usernameToId = new(StringComparer.OrdinalIgnoreCase);

    public Task<UserAccount?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        _byId.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        if (!_usernameToId.TryGetValue(username.Trim(), out var id))
            return Task.FromResult<UserAccount?>(null);
        return GetByIdAsync(id, ct);
    }

    public Task<bool> TryCreateAsync(UserAccount user, CancellationToken ct = default)
    {
        if (!_usernameToId.TryAdd(user.Username, user.Id))
            return Task.FromResult(false);

        if (!_byId.TryAdd(user.Id, user))
        {
            _usernameToId.TryRemove(user.Username, out _);
            return Task.FromResult(false);
        }
        return Task.FromResult(true);
    }

    public Task UpdateAsync(UserAccount user, CancellationToken ct = default)
    {
        if (_byId.TryGetValue(user.Id, out var prev) && !string.Equals(prev.Username, user.Username, StringComparison.OrdinalIgnoreCase))
            _usernameToId.TryRemove(prev.Username, out _);
        _byId[user.Id] = user;
        _usernameToId[user.Username] = user.Id;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<UserAccount>> ListAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<UserAccount> list = _byId.Values
            .OrderByDescending(u => u.Role)
            .ThenByDescending(u => u.GameElo)
            .ToList();
        return Task.FromResult(list);
    }

    public Task<IReadOnlyList<UserProfileDto>> GetLeaderboardAsync(string sortBy = "elo", int limit = 50, CancellationToken ct = default)
    {
        int capped = Math.Clamp(limit, 1, 100);
        IEnumerable<UserAccount> ordered = sortBy.Equals("puzzle", StringComparison.OrdinalIgnoreCase)
            ? _byId.Values.OrderByDescending(u => u.PuzzleElo).ThenByDescending(u => u.PuzzlesSolved)
            : _byId.Values.OrderByDescending(u => u.GameElo).ThenByDescending(u => u.Wins);

        IReadOnlyList<UserProfileDto> list = ordered
            .Take(capped)
            .Select(UserProfileDto.From)
            .ToList();
        return Task.FromResult(list);
    }
}

/// <summary>
/// Stateless HMAC-SHA256 Bearer token issuer/validator + PBKDF2 password hashing.
/// Works across horizontally scaled nodes sharing JWT_SECRET / AUTH_SECRET.
/// </summary>
public sealed class AuthService
{
    private const int Pbkdf2Iterations = 100_000;
    private const int HashSize = 32;
    private readonly byte[] _signingKey;
    private readonly IUserStore _users;

    private sealed record TokenPayload(string Sub, string Role, long Exp);

    public AuthService(IUserStore users, IHostEnvironment? env = null)
    {
        _users = users;
        var configuredSecret = Environment.GetEnvironmentVariable("AUTH_SECRET");
        if (!string.IsNullOrWhiteSpace(configuredSecret))
        {
            _signingKey = SHA256.HashData(Encoding.UTF8.GetBytes(configuredSecret));
        }
        else if (env is null || env.IsDevelopment())
        {
            _signingKey = SHA256.HashData(Encoding.UTF8.GetBytes("scalechess-dev-secret-local-only-not-for-prod"));
        }
        else
        {
            // Never use a hardcoded secret in Production; generate a CSPRNG key per instance.
            // Set AUTH_SECRET env var in multi-node deployments so tokens validate across nodes.
            _signingKey = RandomNumberGenerator.GetBytes(32);
        }

        SeedDefaultAdmin(env);
    }

    private void SeedDefaultAdmin(IHostEnvironment? env)
    {
        string? adminPass = Environment.GetEnvironmentVariable("SEED_ADMIN_PASS");
        bool isDev = env is null || env.IsDevelopment();

        if (string.IsNullOrWhiteSpace(adminPass))
        {
            if (!isDev) return; // Do not seed a weak default admin password in Production.
            adminPass = "Admin123!";
        }

        string adminUser = Environment.GetEnvironmentVariable("SEED_ADMIN_USER") ?? "admin";
        var (hash, salt) = HashPassword(adminPass);
        _users.TryCreateAsync(new UserAccount
        {
            Id = "usr-admin",
            Username = adminUser,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.Admin,
            GameElo = 1850,
            PuzzleElo = 1900,
            Wins = 12,
            Losses = 4,
            Draws = 2,
            PuzzlesSolved = 8
        }).GetAwaiter().GetResult();
    }

    public async Task<(AuthResponse? Response, string? Error)> RegisterAsync(RegisterRequest req, CancellationToken ct = default)
    {
        string username = req.Username?.Trim() ?? "";
        string password = req.Password ?? "";

        if (username.Length < 3 || username.Length > 20)
            return (null, "Username must be between 3 and 20 characters.");
        if (password.Length < 6)
            return (null, "Password must be at least 6 characters.");

        if (await _users.GetByUsernameAsync(username, ct) is not null)
            return (null, "Username is already taken.");

        var (hash, salt) = HashPassword(password);
        var user = new UserAccount
        {
            Id = $"usr-{Guid.NewGuid().ToString("N")[..10]}",
            Username = username,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.Player,
            GameElo = EloCalculator.DefaultElo,
            PuzzleElo = EloCalculator.DefaultPuzzleElo
        };

        if (!await _users.TryCreateAsync(user, ct))
            return (null, "Username is already taken.");

        return (new AuthResponse(IssueToken(user), UserProfileDto.From(user)), null);
    }

    public async Task<(AuthResponse? Response, string? Error)> LoginAsync(LoginRequest req, CancellationToken ct = default)
    {
        string username = req.Username?.Trim() ?? "";
        string password = req.Password ?? "";

        var user = await _users.GetByUsernameAsync(username, ct);
        if (user is null || !VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            return (null, "Invalid username or password.");

        return (new AuthResponse(IssueToken(user), UserProfileDto.From(user)), null);
    }

    public async Task<UserAccount?> AuthenticateRequestAsync(HttpRequest http, CancellationToken ct = default)
    {
        var authHeader = http.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;

        var token = authHeader["Bearer ".Length..].Trim();
        var userId = ValidateToken(token);
        if (userId is null) return null;

        return await _users.GetByIdAsync(userId, ct);
    }

    public string IssueToken(UserAccount user)
    {
        var payload = new TokenPayload(
            user.Id,
            user.Role.ToString(),
            DateTimeOffset.UtcNow.AddDays(14).ToUnixTimeSeconds());
        var payloadB64 = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var sig = HMACSHA256.HashData(_signingKey, Encoding.UTF8.GetBytes(payloadB64));
        return $"{payloadB64}.{Base64UrlEncode(sig)}";
    }

    public string? ValidateToken(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 2) return null;

            var expectedSig = HMACSHA256.HashData(_signingKey, Encoding.UTF8.GetBytes(parts[0]));
            var actualSig = Base64UrlDecode(parts[1]);
            if (!CryptographicOperations.FixedTimeEquals(expectedSig, actualSig))
                return null;

            var payloadBytes = Base64UrlDecode(parts[0]);
            var payload = JsonSerializer.Deserialize<TokenPayload>(payloadBytes);
            if (payload is null || payload.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                return null;

            return payload.Sub;
        }
        catch
        {
            return null;
        }
    }

    private static (string Hash, string Salt) HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, HashSize);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    private static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        byte[] salt = Convert.FromBase64String(storedSalt);
        byte[] expected = Convert.FromBase64String(storedHash);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, HashSize);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        int pad = s.Length % 4;
        if (pad == 2) s += "==";
        else if (pad == 3) s += "=";
        return Convert.FromBase64String(s);
    }
}
