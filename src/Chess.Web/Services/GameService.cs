using System.Security.Cryptography;
using System.Text.Json;
using Chess.Engine;
using Chess.Web.Infrastructure;
using Chess.Web.Models;

namespace Chess.Web.Services;

public sealed class GameService
{
    private const int MaxCasRetries = 6;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly IGameStore _store;
    private readonly IGameEventBus _eventBus;
    private readonly IUserStore? _users;
    private readonly TimeSpan _botMoveDelay;

    public string NodeId { get; }

    public GameService(IGameStore store, IGameEventBus eventBus, TimeSpan? botMoveDelay = null, IUserStore? users = null)
    {
        _store = store;
        _eventBus = eventBus;
        _users = users;
        _botMoveDelay = botMoveDelay ?? TimeSpan.FromMilliseconds(180);
        NodeId = Environment.GetEnvironmentVariable("NODE_ID")
            ?? $"{Environment.MachineName}-{Environment.ProcessId}";
    }

    public async Task<CreateOrJoinResponse> CreateGameAsync(
        CreateGameRequest req,
        CancellationToken ct = default,
        UserAccount? authUser = null)
    {
        string gameId = GenerateShortId();
        string playerToken = GenerateToken();
        string playerName = authUser?.Username ?? SanitizeName(req.PlayerName, "Player");

        int timeSec = Math.Clamp(req.TimeSeconds, 30, 3600);
        int incSec = Math.Clamp(req.IncrementSeconds, 0, 60);
        int difficulty = Math.Clamp(req.BotDifficulty, 1, 3);

        PieceColor playerColor = req.PreferredColor?.Trim().ToLowerInvariant() switch
        {
            "white" => PieceColor.White,
            "black" => PieceColor.Black,
            _ => Random.Shared.Next(2) == 0 ? PieceColor.White : PieceColor.Black
        };

        var initialBoard = new ChessBoard();
        var now = DateTimeOffset.UtcNow;

        var record = new GameRecord
        {
            Id = gameId,
            Version = 1,
            IsPublic = req.IsPublic,
            Fen = initialBoard.ToFen(),
            SideToMove = PieceColor.White,
            Outcome = GameOutcome.Ongoing,
            InCheck = false,
            WhiteName = playerColor == PieceColor.White ? playerName : (req.VsBot ? $"Bot (Lvl {difficulty})" : null),
            BlackName = playerColor == PieceColor.Black ? playerName : (req.VsBot ? $"Bot (Lvl {difficulty})" : null),
            WhiteUserId = playerColor == PieceColor.White ? authUser?.Id : null,
            BlackUserId = playerColor == PieceColor.Black ? authUser?.Id : null,
            WhiteToken = playerColor == PieceColor.White ? playerToken : null,
            BlackToken = playerColor == PieceColor.Black ? playerToken : null,
            IsBotGame = req.VsBot,
            BotColor = playerColor.Opposite(),
            BotDifficulty = difficulty,
            InitialTimeSeconds = timeSec,
            IncrementSeconds = incSec,
            WhiteTimeMs = timeSec * 1000L,
            BlackTimeMs = timeSec * 1000L,
            LastClockUpdateUtc = null,
            PositionCounts = new Dictionary<string, int> { [initialBoard.GetRepetitionKey()] = 1 },
            CreatedUtc = now,
            UpdatedUtc = now
        };

        await _store.TryCreateAsync(record, ct);

        // If bot plays White, immediately make its opening move
        if (record.IsBotGame && record.BotColor == PieceColor.White)
        {
            var afterBot = await ApplyBotMoveAsync(gameId, ct);
            if (afterBot is not null) record = afterBot;
        }

        await PublishSnapshotAsync(record, ct);

        return new CreateOrJoinResponse(
            gameId,
            playerToken,
            playerColor.ToLowerName(),
            BuildSnapshot(record, playerToken, DateTimeOffset.UtcNow));
    }

    public async Task<(CreateOrJoinResponse? Response, string? Error)> JoinGameAsync(
        string gameId,
        JoinGameRequest req,
        string? existingToken,
        CancellationToken ct = default,
        UserAccount? authUser = null)
    {
        string playerName = authUser?.Username ?? SanitizeName(req.PlayerName, "Opponent");

        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null) return (null, "Game not found.");

            // Reconnecting player with an existing token
            if (!string.IsNullOrEmpty(existingToken))
            {
                if (existingToken == game.WhiteToken)
                    return (new CreateOrJoinResponse(game.Id, existingToken, "white", BuildSnapshot(game, existingToken, DateTimeOffset.UtcNow)), null);
                if (existingToken == game.BlackToken)
                    return (new CreateOrJoinResponse(game.Id, existingToken, "black", BuildSnapshot(game, existingToken, DateTimeOffset.UtcNow)), null);
            }

            if (game.IsBotGame || !game.IsWaitingForOpponent)
                return (null, "Game already has two players. You can still spectate.");

            string newToken = GenerateToken();
            bool joinAsWhite = string.IsNullOrEmpty(game.WhiteToken);
            var now = DateTimeOffset.UtcNow;

            var updated = game with
            {
                Version = game.Version + 1,
                WhiteName = joinAsWhite ? playerName : game.WhiteName,
                WhiteUserId = joinAsWhite ? authUser?.Id : game.WhiteUserId,
                WhiteToken = joinAsWhite ? newToken : game.WhiteToken,
                BlackName = joinAsWhite ? game.BlackName : playerName,
                BlackUserId = joinAsWhite ? game.BlackUserId : authUser?.Id,
                BlackToken = joinAsWhite ? game.BlackToken : newToken,
                UpdatedUtc = now
            };

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                await PublishSnapshotAsync(updated, ct);
                return (new CreateOrJoinResponse(
                    updated.Id,
                    newToken,
                    joinAsWhite ? "white" : "black",
                    BuildSnapshot(updated, newToken, now)), null);
            }
        }

        return (null, "Concurrent update conflict. Please retry.");
    }

    public async Task<GameRecord> CreateMatchedGameAsync(
        string whiteName,
        string whiteToken,
        string blackName,
        string blackToken,
        int timeSec,
        int incSec,
        CancellationToken ct = default)
    {
        var board = new ChessBoard();
        var now = DateTimeOffset.UtcNow;
        var record = new GameRecord
        {
            Id = GenerateShortId(),
            Version = 1,
            IsPublic = true,
            Fen = board.ToFen(),
            SideToMove = PieceColor.White,
            Outcome = GameOutcome.Ongoing,
            WhiteName = whiteName,
            BlackName = blackName,
            WhiteToken = whiteToken,
            BlackToken = blackToken,
            InitialTimeSeconds = timeSec,
            IncrementSeconds = incSec,
            WhiteTimeMs = timeSec * 1000L,
            BlackTimeMs = timeSec * 1000L,
            PositionCounts = new Dictionary<string, int> { [board.GetRepetitionKey()] = 1 },
            CreatedUtc = now,
            UpdatedUtc = now
        };

        await _store.TryCreateAsync(record, ct);
        await PublishSnapshotAsync(record, ct);
        return record;
    }

    public async Task<GameSnapshotDto?> GetSnapshotAsync(string gameId, string? playerToken, CancellationToken ct = default)
    {
        var game = await _store.GetAsync(gameId, ct);
        if (game is null) return null;
        return BuildSnapshot(game, playerToken, DateTimeOffset.UtcNow);
    }

    public Task<IReadOnlyList<GameSummaryDto>> ListPublicGamesAsync(int limit = 25, CancellationToken ct = default) =>
        _store.ListPublicAsync(limit, ct);

    public async Task<(GameSnapshotDto? Snapshot, string? Error)> MakeMoveAsync(
        string gameId,
        string? playerToken,
        SubmitMoveRequest req,
        CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null) return (null, "Game not found.");
            if (game.Outcome.IsFinished()) return (null, "Game is already finished.");
            if (game.IsWaitingForOpponent) return (null, "Waiting for an opponent to join.");

            var callerColor = ResolvePlayerColor(game, playerToken);
            if (callerColor is null) return (null, "Spectators cannot submit moves.");
            if (callerColor.Value != game.SideToMove) return (null, "It is not your turn.");

            var now = DateTimeOffset.UtcNow;
            var (whiteMs, blackMs, _, timeoutOutcome) = ComputeLiveClocks(game, now);

            if (timeoutOutcome.IsFinished())
            {
                var timedOut = game with
                {
                    Version = game.Version + 1,
                    Outcome = timeoutOutcome,
                    WhiteTimeMs = whiteMs,
                    BlackTimeMs = blackMs,
                    LastClockUpdateUtc = now,
                    UpdatedUtc = now
                };
                if (await _store.TryUpdateAsync(timedOut, game.Version, ct))
                {
                    timedOut = await TryApplyEloUpdatesAsync(timedOut, ct);
                    await PublishSnapshotAsync(timedOut, ct);
                    return (BuildSnapshot(timedOut, playerToken, now), null);
                }
                continue;
            }

            var board = ChessBoard.FromFen(game.Fen);
            var result = board.TryMakeMove(req.From, req.To, req.Promotion, game.PositionCounts);
            if (!result.Success)
                return (null, result.Error ?? "Illegal move.");

            // Apply increment to the player who just moved (once clock was running)
            if (game.Moves.Count >= 1)
            {
                long incMs = game.IncrementSeconds * 1000L;
                if (callerColor.Value == PieceColor.White) whiteMs += incMs;
                else blackMs += incMs;
            }

            var nextCounts = new Dictionary<string, int>(game.PositionCounts);
            string repKey = board.GetRepetitionKey();
            nextCounts[repKey] = nextCounts.TryGetValue(repKey, out int c) ? c + 1 : 1;

            var nextMoves = new List<MoveEntry>(game.Moves.Count + 1);
            nextMoves.AddRange(game.Moves);
            nextMoves.Add(new MoveEntry(
                Square.ToAlgebraic(result.AppliedMove.From),
                Square.ToAlgebraic(result.AppliedMove.To),
                result.AppliedMove.Promotion == PieceType.None ? null : result.AppliedMove.Promotion.ToString().ToLowerInvariant(),
                result.San,
                result.NewFen,
                now));

            var updated = game with
            {
                Version = game.Version + 1,
                Fen = result.NewFen,
                SideToMove = board.SideToMove,
                Outcome = result.Outcome,
                InCheck = result.IsCheck,
                WhiteTimeMs = whiteMs,
                BlackTimeMs = blackMs,
                LastClockUpdateUtc = now,
                DrawOfferBy = null,
                LastMoveFrom = Square.ToAlgebraic(result.AppliedMove.From),
                LastMoveTo = Square.ToAlgebraic(result.AppliedMove.To),
                Moves = nextMoves,
                PositionCounts = nextCounts,
                UpdatedUtc = now
            };

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                updated = await TryApplyEloUpdatesAsync(updated, ct);
                await PublishSnapshotAsync(updated, ct);

                // Trigger bot response if applicable
                if (updated.IsBotGame && !updated.Outcome.IsFinished() && updated.SideToMove == updated.BotColor)
                {
                    if (_botMoveDelay == TimeSpan.Zero)
                    {
                        var afterBot = await ApplyBotMoveAsync(updated.Id, ct);
                        if (afterBot is not null)
                            return (BuildSnapshot(afterBot, playerToken, DateTimeOffset.UtcNow), null);
                    }
                    else
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await Task.Delay(_botMoveDelay);
                                await ApplyBotMoveAsync(updated.Id, CancellationToken.None);
                            }
                            catch { /* Logged / ignored if game ended */ }
                        });
                    }
                }

                return (BuildSnapshot(updated, playerToken, now), null);
            }
        }

        return (null, "Concurrent move conflict. Please retry.");
    }

    public async Task<GameRecord?> ApplyBotMoveAsync(string gameId, CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null || !game.IsBotGame || game.Outcome.IsFinished() || game.SideToMove != game.BotColor)
                return game;

            var now = DateTimeOffset.UtcNow;
            var (whiteMs, blackMs, _, timeoutOutcome) = ComputeLiveClocks(game, now);
            if (timeoutOutcome.IsFinished())
            {
                var timedOut = game with
                {
                    Version = game.Version + 1,
                    Outcome = timeoutOutcome,
                    WhiteTimeMs = whiteMs,
                    BlackTimeMs = blackMs,
                    LastClockUpdateUtc = now,
                    UpdatedUtc = now
                };
                if (await _store.TryUpdateAsync(timedOut, game.Version, ct))
                {
                    timedOut = await TryApplyEloUpdatesAsync(timedOut, ct);
                    await PublishSnapshotAsync(timedOut, ct);
                    return timedOut;
                }
                continue;
            }

            var board = ChessBoard.FromFen(game.Fen);
            var chosen = ChessBot.ChooseMove(board, game.BotDifficulty);
            if (chosen is null) return game;

            var promoStr = chosen.Value.Promotion == PieceType.None
                ? null
                : chosen.Value.Promotion.ToString().ToLowerInvariant();
            var result = board.TryMakeMove(
                Square.ToAlgebraic(chosen.Value.From),
                Square.ToAlgebraic(chosen.Value.To),
                promoStr,
                game.PositionCounts);
            if (!result.Success) return game;

            if (game.Moves.Count >= 1)
            {
                long incMs = game.IncrementSeconds * 1000L;
                if (game.BotColor == PieceColor.White) whiteMs += incMs;
                else blackMs += incMs;
            }

            var nextCounts = new Dictionary<string, int>(game.PositionCounts);
            string repKey = board.GetRepetitionKey();
            nextCounts[repKey] = nextCounts.TryGetValue(repKey, out int c) ? c + 1 : 1;

            var nextMoves = new List<MoveEntry>(game.Moves.Count + 1);
            nextMoves.AddRange(game.Moves);
            nextMoves.Add(new MoveEntry(
                Square.ToAlgebraic(result.AppliedMove.From),
                Square.ToAlgebraic(result.AppliedMove.To),
                promoStr,
                result.San,
                result.NewFen,
                now));

            var updated = game with
            {
                Version = game.Version + 1,
                Fen = result.NewFen,
                SideToMove = board.SideToMove,
                Outcome = result.Outcome,
                InCheck = result.IsCheck,
                WhiteTimeMs = whiteMs,
                BlackTimeMs = blackMs,
                LastClockUpdateUtc = now,
                DrawOfferBy = null,
                LastMoveFrom = Square.ToAlgebraic(result.AppliedMove.From),
                LastMoveTo = Square.ToAlgebraic(result.AppliedMove.To),
                Moves = nextMoves,
                PositionCounts = nextCounts,
                UpdatedUtc = now
            };

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                updated = await TryApplyEloUpdatesAsync(updated, ct);
                await PublishSnapshotAsync(updated, ct);
                return updated;
            }
        }

        return null;
    }

    public async Task<(GameSnapshotDto? Snapshot, string? Error)> ResignAsync(
        string gameId,
        string? playerToken,
        CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null) return (null, "Game not found.");
            if (game.Outcome.IsFinished()) return (null, "Game is already finished.");

            var color = ResolvePlayerColor(game, playerToken);
            if (color is null) return (null, "Only active players can resign.");

            var now = DateTimeOffset.UtcNow;
            var (whiteMs, blackMs, _, _) = ComputeLiveClocks(game, now);

            var updated = game with
            {
                Version = game.Version + 1,
                Outcome = color.Value == PieceColor.White
                    ? GameOutcome.BlackWinsByResignation
                    : GameOutcome.WhiteWinsByResignation,
                WhiteTimeMs = whiteMs,
                BlackTimeMs = blackMs,
                LastClockUpdateUtc = now,
                DrawOfferBy = null,
                UpdatedUtc = now
            };

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                updated = await TryApplyEloUpdatesAsync(updated, ct);
                await PublishSnapshotAsync(updated, ct);
                return (BuildSnapshot(updated, playerToken, now), null);
            }
        }

        return (null, "Concurrent update conflict.");
    }

    public async Task<(GameSnapshotDto? Snapshot, string? Error)> OfferOrAcceptDrawAsync(
        string gameId,
        string? playerToken,
        CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null) return (null, "Game not found.");
            if (game.Outcome.IsFinished()) return (null, "Game is already finished.");
            if (game.IsBotGame) return (null, "Bot does not accept draw offers.");

            var color = ResolvePlayerColor(game, playerToken);
            if (color is null) return (null, "Only active players can offer a draw.");

            var mySide = color.Value.ToLowerName();
            var now = DateTimeOffset.UtcNow;
            var (whiteMs, blackMs, _, _) = ComputeLiveClocks(game, now);

            GameRecord updated;
            if (!string.IsNullOrEmpty(game.DrawOfferBy) && game.DrawOfferBy != mySide)
            {
                // Accept opponent's draw offer
                updated = game with
                {
                    Version = game.Version + 1,
                    Outcome = GameOutcome.DrawByAgreement,
                    WhiteTimeMs = whiteMs,
                    BlackTimeMs = blackMs,
                    LastClockUpdateUtc = now,
                    DrawOfferBy = null,
                    UpdatedUtc = now
                };
            }
            else
            {
                updated = game with
                {
                    Version = game.Version + 1,
                    DrawOfferBy = mySide,
                    UpdatedUtc = now
                };
            }

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                updated = await TryApplyEloUpdatesAsync(updated, ct);
                await PublishSnapshotAsync(updated, ct);
                return (BuildSnapshot(updated, playerToken, now), null);
            }
        }

        return (null, "Concurrent update conflict.");
    }

    public async Task<(GameSnapshotDto? Snapshot, string? Error)> ClaimTimeoutAsync(
        string gameId,
        string? playerToken,
        CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxCasRetries; attempt++)
        {
            var game = await _store.GetAsync(gameId, ct);
            if (game is null) return (null, "Game not found.");
            if (game.Outcome.IsFinished()) return (BuildSnapshot(game, playerToken, DateTimeOffset.UtcNow), null);

            var now = DateTimeOffset.UtcNow;
            var (whiteMs, blackMs, _, timeoutOutcome) = ComputeLiveClocks(game, now);
            if (!timeoutOutcome.IsFinished())
                return (null, "No player has run out of time yet.");

            var updated = game with
            {
                Version = game.Version + 1,
                Outcome = timeoutOutcome,
                WhiteTimeMs = whiteMs,
                BlackTimeMs = blackMs,
                LastClockUpdateUtc = now,
                UpdatedUtc = now
            };

            if (await _store.TryUpdateAsync(updated, game.Version, ct))
            {
                updated = await TryApplyEloUpdatesAsync(updated, ct);
                await PublishSnapshotAsync(updated, ct);
                return (BuildSnapshot(updated, playerToken, now), null);
            }
        }

        return (null, "Concurrent update conflict.");
    }

    public static (long WhiteMs, long BlackMs, bool ClockRunning, GameOutcome TimeoutOutcome) ComputeLiveClocks(
        GameRecord game,
        DateTimeOffset now)
    {
        long whiteMs = game.WhiteTimeMs;
        long blackMs = game.BlackTimeMs;

        bool running = !game.Outcome.IsFinished()
            && !game.IsWaitingForOpponent
            && game.Moves.Count >= 1
            && game.LastClockUpdateUtc.HasValue;

        if (!running)
            return (whiteMs, blackMs, false, GameOutcome.Ongoing);

        long elapsed = Math.Max(0, (long)(now - game.LastClockUpdateUtc!.Value).TotalMilliseconds);
        if (game.SideToMove == PieceColor.White)
        {
            whiteMs = Math.Max(0, whiteMs - elapsed);
            if (whiteMs == 0)
                return (0, blackMs, false, GameOutcome.BlackWinsByTimeout);
        }
        else
        {
            blackMs = Math.Max(0, blackMs - elapsed);
            if (blackMs == 0)
                return (whiteMs, 0, false, GameOutcome.WhiteWinsByTimeout);
        }

        return (whiteMs, blackMs, true, GameOutcome.Ongoing);
    }

    public GameSnapshotDto BuildSnapshot(GameRecord game, string? playerToken, DateTimeOffset now)
    {
        var (whiteMs, blackMs, clockRunning, timeoutOutcome) = ComputeLiveClocks(game, now);
        var effectiveOutcome = game.Outcome.IsFinished() ? game.Outcome : timeoutOutcome;

        var yourColor = ResolvePlayerColor(game, playerToken)?.ToLowerName() ?? "spectator";

        var legalMap = new Dictionary<string, List<string>>();
        if (!effectiveOutcome.IsFinished() && !game.IsWaitingForOpponent)
        {
            var board = ChessBoard.FromFen(game.Fen);
            foreach (var move in board.GenerateLegalMoves())
            {
                string from = Square.ToAlgebraic(move.From);
                string to = Square.ToAlgebraic(move.To);
                if (!legalMap.TryGetValue(from, out var list))
                {
                    list = [];
                    legalMap[from] = list;
                }
                if (!list.Contains(to))
                    list.Add(to);
            }
        }

        return new GameSnapshotDto(
            game.Id,
            game.Version,
            game.Fen,
            game.SideToMove.ToLowerName(),
            effectiveOutcome.ToString(),
            effectiveOutcome.Description(),
            effectiveOutcome.Winner(),
            effectiveOutcome.IsFinished(),
            game.InCheck,
            game.IsWaitingForOpponent,
            game.IsBotGame,
            game.BotDifficulty,
            game.WhiteName ?? "Waiting for player...",
            game.BlackName ?? (game.IsBotGame ? $"Bot (Lvl {game.BotDifficulty})" : "Waiting for player..."),
            game.WhiteEloDelta,
            game.BlackEloDelta,
            yourColor,
            game.InitialTimeSeconds,
            game.IncrementSeconds,
            whiteMs,
            blackMs,
            clockRunning,
            game.DrawOfferBy,
            game.LastMoveFrom,
            game.LastMoveTo,
            game.Moves,
            legalMap,
            NodeId);
    }

    private async Task<GameRecord> TryApplyEloUpdatesAsync(GameRecord game, CancellationToken ct)
    {
        if (_users is null || game.EloApplied || !game.Outcome.IsFinished())
            return game;

        var whiteUser = game.WhiteUserId is not null ? await _users.GetByIdAsync(game.WhiteUserId, ct) : null;
        var blackUser = game.BlackUserId is not null ? await _users.GetByIdAsync(game.BlackUserId, ct) : null;
        if (whiteUser is null && blackUser is null)
            return game;

        var winner = game.Outcome.Winner();
        double whiteScore = winner == "white" ? 1.0 : winner == "black" ? 0.0 : 0.5;

        int wElo = whiteUser?.GameElo ?? (game.IsBotGame ? EloCalculator.BotElo(game.BotDifficulty) : EloCalculator.DefaultElo);
        int bElo = blackUser?.GameElo ?? (game.IsBotGame ? EloCalculator.BotElo(game.BotDifficulty) : EloCalculator.DefaultElo);
        int wGames = whiteUser?.GamesPlayed ?? 30;
        int bGames = blackUser?.GamesPlayed ?? 30;

        var (newW, newB, dW, dB) = EloCalculator.Compute(wElo, wGames, bElo, bGames, whiteScore);

        // Claim Elo update atomically via CAS BEFORE mutating user records to prevent double-awarding
        var stamped = game with
        {
            Version = game.Version + 1,
            EloApplied = true,
            WhiteEloDelta = whiteUser is not null ? dW : null,
            BlackEloDelta = blackUser is not null ? dB : null
        };
        if (!await _store.TryUpdateAsync(stamped, game.Version, ct))
            return game;

        if (whiteUser is not null)
        {
            await _users.UpdateAsync(whiteUser with
            {
                GameElo = newW,
                Wins = whiteUser.Wins + (winner == "white" ? 1 : 0),
                Losses = whiteUser.Losses + (winner == "black" ? 1 : 0),
                Draws = whiteUser.Draws + (winner is null ? 1 : 0)
            }, ct);
        }

        if (blackUser is not null)
        {
            await _users.UpdateAsync(blackUser with
            {
                GameElo = newB,
                Wins = blackUser.Wins + (winner == "black" ? 1 : 0),
                Losses = blackUser.Losses + (winner == "white" ? 1 : 0),
                Draws = blackUser.Draws + (winner is null ? 1 : 0)
            }, ct);
        }

        return stamped;
    }

    private Task PublishSnapshotAsync(GameRecord game, CancellationToken ct)
    {
        // Public broadcast snapshot (yourColor = "spectator", client merges its own seat)
        var dto = BuildSnapshot(game, playerToken: null, DateTimeOffset.UtcNow);
        var envelope = JsonSerializer.Serialize(new { type = "state", game = dto }, JsonOpts);
        return _eventBus.PublishAsync(game.Id, envelope, ct);
    }

    public static PieceColor? ResolvePlayerColor(GameRecord game, string? playerToken)
    {
        if (string.IsNullOrEmpty(playerToken)) return null;
        if (string.Equals(game.WhiteToken, playerToken, StringComparison.Ordinal)) return PieceColor.White;
        if (string.Equals(game.BlackToken, playerToken, StringComparison.Ordinal)) return PieceColor.Black;
        return null;
    }

    public static string GenerateShortId()
    {
        const string alphabet = "abcdefghjkmnpqrstuvwxyz23456789";
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);
        Span<char> chars = stackalloc char[8];
        for (int i = 0; i < 8; i++)
            chars[i] = alphabet[bytes[i] % alphabet.Length];
        return new string(chars);
    }

    public static string GenerateToken()
    {
        Span<byte> bytes = stackalloc byte[24];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToHexStringLower(bytes);
    }

    public static string SanitizeName(string? name, string fallback)
    {
        if (string.IsNullOrWhiteSpace(name)) return fallback;
        var clean = name.Trim();
        return clean.Length > 24 ? clean[..24] : clean;
    }
}
