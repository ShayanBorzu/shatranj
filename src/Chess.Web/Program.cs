using System.Threading.RateLimiting;
using Chess.Web.Infrastructure;
using Chess.Web.Models;
using Chess.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Respect cloud PaaS PORT env var (Render, Koyeb, Railway, Cloud Run, Fly.io)
if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")) &&
    int.TryParse(Environment.GetEnvironmentVariable("PORT"), out int cloudPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{cloudPort}");
}

// Forwarded headers so per-IP rate limiting works accurately behind Nginx / Render / Fly proxies
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// --- Storage & Event Bus (InMemory for single-node dev, Redis for horizontal multi-node scaling) ---
var redisHost = builder.Configuration["Redis:Host"] ?? Environment.GetEnvironmentVariable("REDIS_HOST");
var redisPortStr = builder.Configuration["Redis:Port"] ?? Environment.GetEnvironmentVariable("REDIS_PORT");
var redisPassword = builder.Configuration["Redis:Password"] ?? Environment.GetEnvironmentVariable("REDIS_PASSWORD");

if (!string.IsNullOrWhiteSpace(redisHost))
{
    int redisPort = int.TryParse(redisPortStr, out int p) ? p : 6379;
    var redisClient = new RedisClient(redisHost, redisPort, redisPassword);
    builder.Services.AddSingleton(redisClient);
    builder.Services.AddSingleton<IGameStore, RedisGameStore>();
    builder.Services.AddSingleton<IGameEventBus, RedisGameEventBus>();
    builder.Services.AddSingleton<IMatchmakingStore, RedisMatchmakingStore>();
}
else
{
    builder.Services.AddSingleton<IGameStore, InMemoryGameStore>();
    builder.Services.AddSingleton<IGameEventBus, InMemoryGameEventBus>();
    builder.Services.AddSingleton<IMatchmakingStore, InMemoryMatchmakingStore>();
}

builder.Services.AddSingleton<IUserStore, InMemoryUserStore>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<GameService>();
builder.Services.AddSingleton<MatchmakingService>();
builder.Services.AddSingleton<PuzzleService>();
builder.Services.AddSingleton<WebSocketHub>();

// --- Per-IP Rate Limiting to protect cluster under load ---
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("api-write", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseForwardedHeaders();

// Basic security headers
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseRateLimiter();
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(25)
});

app.UseDefaultFiles();
app.UseStaticFiles();

// --- Health & Cluster Diagnostics ---
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.MapGet("/api/stats", (IGameStore store, IGameEventBus bus, GameService svc, WebSocketHub hub, IHostEnvironment env) =>
    Results.Ok(new
    {
        nodeId = svc.NodeId,
        storageProvider = store.ProviderName,
        eventBusProvider = bus.ProviderName,
        activeWebSockets = hub.ActiveConnections,
        isDev = env.IsDevelopment(),
        serverTimeUtc = DateTimeOffset.UtcNow
    }));

// --- Games REST API ---
var api = app.MapGroup("/api");

// --- Auth, Roles & Profile API ---
var authApi = api.MapGroup("/auth");

authApi.MapPost("/register", async (RegisterRequest req, AuthService auth, CancellationToken ct) =>
{
    var (res, error) = await auth.RegisterAsync(req, ct);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(res);
}).RequireRateLimiting("api-write");

authApi.MapPost("/login", async (LoginRequest req, AuthService auth, CancellationToken ct) =>
{
    var (res, error) = await auth.LoginAsync(req, ct);
    return error is not null ? Results.Unauthorized() : Results.Ok(res);
}).RequireRateLimiting("api-write");

authApi.MapGet("/me", async (HttpRequest http, AuthService auth, CancellationToken ct) =>
{
    var user = await auth.AuthenticateRequestAsync(http, ct);
    return user is null ? Results.Unauthorized() : Results.Ok(UserProfileDto.From(user));
});

// --- Leaderboard & Ranks API ---
api.MapGet("/ranks", () => Results.Ok(RankSystem.Tiers));

api.MapGet("/leaderboard", async (string? by, int? limit, IUserStore users, CancellationToken ct) =>
{
    var board = await users.GetLeaderboardAsync(by ?? "elo", limit ?? 50, ct);
    return Results.Ok(board);
});

// --- Admin & Moderator Role Management API ---
var adminApi = api.MapGroup("/admin");

adminApi.MapGet("/users", async (HttpRequest http, AuthService auth, IUserStore users, CancellationToken ct) =>
{
    var caller = await auth.AuthenticateRequestAsync(http, ct);
    if (caller is null) return Results.Unauthorized();
    if (caller.Role < UserRole.Moderator) return Results.Forbid();

    var all = await users.ListAllAsync(ct);
    return Results.Ok(all.Select(UserProfileDto.From));
});

adminApi.MapPut("/users/{id}/role", async (string id, UpdateRoleRequest req, HttpRequest http, AuthService auth, IUserStore users, CancellationToken ct) =>
{
    var caller = await auth.AuthenticateRequestAsync(http, ct);
    if (caller is null) return Results.Unauthorized();
    if (caller.Role < UserRole.Admin) return Results.Forbid();

    if (!Enum.TryParse<UserRole>(req.Role, ignoreCase: true, out var newRole) || newRole == UserRole.Guest)
        return Results.BadRequest(new ApiError("Invalid role. Use Player, Moderator, or Admin."));

    var target = await users.GetByIdAsync(id, ct);
    if (target is null) return Results.NotFound(new ApiError("User not found."));

    if (caller.Id == target.Id && newRole != UserRole.Admin)
        return Results.BadRequest(new ApiError("Admins cannot demote themselves."));

    var updated = target with { Role = newRole };
    await users.UpdateAsync(updated, ct);
    return Results.Ok(UserProfileDto.From(updated));
});

adminApi.MapPut("/users/{id}/elo", async (string id, UpdateEloRequest req, HttpRequest http, AuthService auth, IUserStore users, CancellationToken ct) =>
{
    var caller = await auth.AuthenticateRequestAsync(http, ct);
    if (caller is null) return Results.Unauthorized();
    if (caller.Role < UserRole.Admin) return Results.Forbid();

    var target = await users.GetByIdAsync(id, ct);
    if (target is null) return Results.NotFound(new ApiError("User not found."));

    var updated = target with
    {
        GameElo = req.GameElo.HasValue ? Math.Clamp(req.GameElo.Value, EloCalculator.MinElo, EloCalculator.MaxElo) : target.GameElo,
        PuzzleElo = req.PuzzleElo.HasValue ? Math.Clamp(req.PuzzleElo.Value, EloCalculator.MinElo, EloCalculator.MaxElo) : target.PuzzleElo
    };
    await users.UpdateAsync(updated, ct);
    return Results.Ok(UserProfileDto.From(updated));
});

api.MapGet("/games", async (int? limit, GameService svc, CancellationToken ct) =>
{
    var list = await svc.ListPublicGamesAsync(limit ?? 25, ct);
    return Results.Ok(list);
});

api.MapPost("/games", async (CreateGameRequest req, HttpRequest http, AuthService auth, GameService svc, CancellationToken ct) =>
{
    var user = await auth.AuthenticateRequestAsync(http, ct);
    var created = await svc.CreateGameAsync(req, ct, user);
    return Results.Created($"/api/games/{created.GameId}", created);
}).RequireRateLimiting("api-write");

api.MapGet("/games/{id}", async (string id, HttpRequest http, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var snapshot = await svc.GetSnapshotAsync(id, token, ct);
    return snapshot is null ? Results.NotFound(new ApiError("Game not found.")) : Results.Ok(snapshot);
});

api.MapPost("/games/{id}/join", async (string id, JoinGameRequest? req, HttpRequest http, AuthService auth, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var user = await auth.AuthenticateRequestAsync(http, ct);
    var (res, error) = await svc.JoinGameAsync(id, req ?? new JoinGameRequest(null), token, ct, user);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(res);
}).RequireRateLimiting("api-write");

api.MapPost("/games/{id}/moves", async (string id, SubmitMoveRequest req, HttpRequest http, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var (snapshot, error) = await svc.MakeMoveAsync(id, token, req, ct);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(snapshot);
}).RequireRateLimiting("api-write");

api.MapPost("/games/{id}/resign", async (string id, HttpRequest http, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var (snapshot, error) = await svc.ResignAsync(id, token, ct);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(snapshot);
}).RequireRateLimiting("api-write");

api.MapPost("/games/{id}/draw", async (string id, HttpRequest http, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var (snapshot, error) = await svc.OfferOrAcceptDrawAsync(id, token, ct);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(snapshot);
}).RequireRateLimiting("api-write");

api.MapPost("/games/{id}/flag", async (string id, HttpRequest http, GameService svc, CancellationToken ct) =>
{
    var token = http.Headers["X-Player-Token"].FirstOrDefault();
    var (snapshot, error) = await svc.ClaimTimeoutAsync(gameId: id, playerToken: token, ct);
    return error is not null ? Results.BadRequest(new ApiError(error)) : Results.Ok(snapshot);
}).RequireRateLimiting("api-write");

// --- Matchmaking API ---
api.MapPost("/matchmaking/join", async (MatchmakingJoinRequest req, MatchmakingService mm, CancellationToken ct) =>
{
    var result = await mm.JoinQueueAsync(req, ct);
    return Results.Ok(result);
}).RequireRateLimiting("api-write");

api.MapGet("/matchmaking/{ticketId}", async (string ticketId, MatchmakingService mm, CancellationToken ct) =>
{
    var result = await mm.GetStatusAsync(ticketId, ct);
    return result is null ? Results.NotFound(new ApiError("Ticket not found.")) : Results.Ok(result);
});

// --- Daily Puzzle & 0 Elo -> GM Roadmap API ---
api.MapGet("/puzzles/roadmap", (HttpContext ctx, PuzzleService puzzles) =>
{
    ctx.Response.Headers.CacheControl = "public, max-age=300";
    return Results.Ok(puzzles.GetRoadmap());
});

api.MapGet("/puzzles/daily", (HttpContext ctx, PuzzleService puzzles) =>
{
    ctx.Response.Headers.CacheControl = "public, max-age=300";
    return Results.Ok(puzzles.GetDailyPuzzle());
});

api.MapGet("/puzzles/{id}", (string id, PuzzleService puzzles) =>
{
    var dto = puzzles.GetPuzzle(id);
    return dto is null ? Results.NotFound(new ApiError("Puzzle not found.")) : Results.Ok(dto);
});

api.MapGet("/puzzles/{id}/hint", (string id, int? moveIndex, PuzzleService puzzles) =>
{
    var hint = puzzles.GetHint(id, moveIndex ?? 0);
    return hint is null ? Results.NotFound(new ApiError("Hint not available.")) : Results.Ok(hint);
});

api.MapGet("/puzzles/{id}/solution", (string id, PuzzleService puzzles) =>
{
    var sol = puzzles.RevealSolution(id);
    return sol is null ? Results.NotFound(new ApiError("Puzzle not found.")) : Results.Ok(sol);
});

api.MapPost("/puzzles/{id}/move", async (string id, PuzzleMoveRequest req, HttpRequest http, AuthService auth, IUserStore users, PuzzleService puzzles, CancellationToken ct) =>
{
    var res = puzzles.ValidateStep(id, req);
    if (res is null) return Results.NotFound(new ApiError("Puzzle not found."));

    if (res.Solved)
    {
        var user = await auth.AuthenticateRequestAsync(http, ct);
        var puzzleDetail = puzzles.GetPuzzle(id);
        if (user is not null && puzzleDetail is not null)
        {
            var solvedIds = new HashSet<string>(user.SolvedPuzzleIds, StringComparer.OrdinalIgnoreCase);
            if (solvedIds.Add(puzzleDetail.Id))
            {
                await users.UpdateAsync(user with
                {
                    PuzzleElo = EloCalculator.ComputePuzzleSolve(user.PuzzleElo, puzzleDetail.Rating),
                    PuzzlesSolved = user.PuzzlesSolved + 1,
                    SolvedPuzzleIds = solvedIds
                }, ct);
            }
        }
    }
    return Results.Ok(res);
}).RequireRateLimiting("api-write");

// --- Real-Time WebSocket Endpoint ---
app.Map("/ws/games/{id}", async (HttpContext ctx, string id, WebSocketHub hub) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var token = ctx.Request.Query["token"].FirstOrDefault();
    await hub.HandleConnectionAsync(ctx, id, token);
});

// Deep-link fallback for /game/{id}
app.MapFallbackToFile("/game/{**slug}", "index.html");

app.Run();
