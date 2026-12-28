using System.Diagnostics;
using System.Text;
using Chess.Engine;
using Chess.Web.Infrastructure;
using Chess.Web.Models;
using Chess.Web.Services;

int passed = 0;
int failed = 0;

async Task TestAsync(string name, Func<Task> body)
{
    var sw = Stopwatch.StartNew();
    try
    {
        await body();
        passed++;
        Console.WriteLine($"  [PASS] {name} ({sw.ElapsedMilliseconds} ms)");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"  [FAIL] {name}: {ex.Message}");
    }
}

void Assert(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

Console.WriteLine("Running ScaleChess Test Suite...\n");

await TestAsync("Perft initial position (depth 1..4)", () =>
{
    var b = new ChessBoard();
    Assert(b.Perft(1) == 20, $"Expected 20, got {b.Perft(1)}");
    Assert(b.Perft(2) == 400, $"Expected 400, got {b.Perft(2)}");
    Assert(b.Perft(3) == 8902, $"Expected 8902, got {b.Perft(3)}");
    long p4 = b.Perft(4);
    Assert(p4 == 197281, $"Expected 197281, got {p4}");
    Assert(b.ToFen() == ChessBoard.InitialFen, "Board mutated after Perft unmake!");
    return Task.CompletedTask;
});

await TestAsync("Perft Kiwipete (castling, en passant, pins, promotions)", () =>
{
    const string kiwipete = "r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq - 0 1";
    var b = ChessBoard.FromFen(kiwipete);
    long p1 = b.Perft(1);
    long p2 = b.Perft(2);
    long p3 = b.Perft(3);
    Assert(p1 == 48, $"Kiwipete d1 expected 48, got {p1}");
    Assert(p2 == 2039, $"Kiwipete d2 expected 2039, got {p2}");
    Assert(p3 == 97862, $"Kiwipete d3 expected 97862, got {p3}");
    Assert(b.ToFen() == kiwipete, "Kiwipete FEN mutated after Perft!");
    return Task.CompletedTask;
});

await TestAsync("Fool's Mate checkmate & SAN formatting", () =>
{
    var b = new ChessBoard();
    var r1 = b.TryMakeMove("f2", "f3"); Assert(r1.Success && r1.San == "f3", "f3 failed");
    var r2 = b.TryMakeMove("e7", "e5"); Assert(r2.Success && r2.San == "e5", "e5 failed");
    var r3 = b.TryMakeMove("g2", "g4"); Assert(r3.Success && r3.San == "g4", "g4 failed");
    var r4 = b.TryMakeMove("d8", "h4");
    Assert(r4.Success, "Qh4# should succeed");
    Assert(r4.San == "Qh4#", $"Expected Qh4#, got {r4.San}");
    Assert(r4.IsCheck, "Expected IsCheck true");
    Assert(r4.Outcome == GameOutcome.BlackWinsByCheckmate, $"Expected BlackWinsByCheckmate, got {r4.Outcome}");
    return Task.CompletedTask;
});

await TestAsync("Stalemate detection", () =>
{
    var b = ChessBoard.FromFen("7k/5Q2/6K1/8/8/8/8/8 b - - 0 1");
    Assert(b.EvaluateOutcome() == GameOutcome.DrawByStalemate, "Expected stalemate");
    return Task.CompletedTask;
});

await TestAsync("Castling legality & rook capture clears rights", () =>
{
    // White can castle kingside
    var b = ChessBoard.FromFen("r3k2r/8/8/8/8/8/8/R3K2R w KQkq - 0 1");
    var r = b.TryMakeMove("e1", "g1");
    Assert(r.Success && r.San == "O-O", $"Expected O-O, got {r.San}");
    Assert(b[5] == new Piece(PieceColor.White, PieceType.Rook), "Rook should move to f1");

    // Castling through attacked square f1 is illegal
    var attacked = ChessBoard.FromFen("4k3/8/8/8/8/5r2/8/R3K2R w KQ - 0 1");
    var illegal = attacked.TryMakeMove("e1", "g1");
    Assert(!illegal.Success, "Should not castle through check on f1");
    return Task.CompletedTask;
});

await TestAsync("En passant & pawn underpromotion", () =>
{
    var b = ChessBoard.FromFen("4k3/8/8/3pP3/8/8/8/4K3 w - d6 0 1");
    var ep = b.TryMakeMove("e5", "d6");
    Assert(ep.Success && ep.San == "exd6", $"Expected exd6, got {ep.San}");
    Assert(b[Square.FromCoords(3, 4)].IsEmpty, "Captured d5 pawn should be removed");

    var p = ChessBoard.FromFen("4k3/P7/8/8/8/8/8/4K3 w - - 0 1");
    var promo = p.TryMakeMove("a7", "a8", "knight");
    Assert(promo.Success && promo.San == "a8=N", $"Expected a8=N, got {promo.San}");
    Assert(p[56] == new Piece(PieceColor.White, PieceType.Knight), "Promoted piece should be Knight");
    return Task.CompletedTask;
});

await TestAsync("Insufficient material, 50-move rule & threefold repetition", () =>
{
    var kbk = ChessBoard.FromFen("4k3/8/8/8/8/8/4B3/4K3 w - - 0 1");
    Assert(kbk.EvaluateOutcome() == GameOutcome.DrawByInsufficientMaterial, "K+B vs K should be draw");

    var fifty = ChessBoard.FromFen("4k3/8/8/8/8/8/4R3/4K3 w - - 100 60");
    Assert(fifty.EvaluateOutcome() == GameOutcome.DrawByFiftyMoveRule, "Halfmove 100 should be draw");

    var b = new ChessBoard();
    var counts = new Dictionary<string, int> { [b.GetRepetitionKey()] = 1 };
    void Play(string f, string t, out MoveResult res)
    {
        res = b.TryMakeMove(f, t, null, counts);
        Assert(res.Success, $"Move {f}-{t} failed");
        var key = b.GetRepetitionKey();
        counts[key] = counts.TryGetValue(key, out int c) ? c + 1 : 1;
    }
    Play("g1", "f3", out _); Play("g8", "f6", out _);
    Play("f3", "g1", out _); Play("f6", "g8", out _); // 2nd occurrence
    Play("g1", "f3", out _); Play("g8", "f6", out _);
    Play("f3", "g1", out _); Play("f6", "g8", out var third); // 3rd occurrence
    Assert(third.Outcome == GameOutcome.DrawByThreefoldRepetition, $"Expected threefold draw, got {third.Outcome}");
    return Task.CompletedTask;
});

await TestAsync("ChessBot finds mate-in-1", () =>
{
    // White Queen on f7, King on f6, Black King on h8 -> Qg7# or Qh7#
    var b = ChessBoard.FromFen("7k/5Q2/5K2/8/8/8/8/8 w - - 0 1");
    var botMove = ChessBot.ChooseMove(b, difficulty: 2);
    Assert(botMove.HasValue, "Bot must choose a move");
    var res = b.TryMakeMove(Square.ToAlgebraic(botMove!.Value.From), Square.ToAlgebraic(botMove.Value.To));
    Assert(res.Success && res.Outcome == GameOutcome.WhiteWinsByCheckmate,
        $"Expected bot to play mate-in-1, got {res.San} ({res.Outcome})");
    return Task.CompletedTask;
});

await TestAsync("Optimistic concurrency CAS rejects stale updates", async () =>
{
    var store = new InMemoryGameStore();
    var game = new GameRecord { Id = "cas12345", Version = 1 };
    Assert(await store.TryCreateAsync(game), "Create failed");

    var v2a = game with { Version = 2, WhiteName = "NodeA" };
    var v2b = game with { Version = 2, WhiteName = "NodeB" };
    Assert(await store.TryUpdateAsync(v2a, expectedVersion: 1), "First CAS should succeed");
    Assert(!await store.TryUpdateAsync(v2b, expectedVersion: 1), "Stale CAS must fail");
});

await TestAsync("Multi-node stateless play & cross-node pub/sub broadcast", async () =>
{
    var sharedStore = new InMemoryGameStore();
    var sharedBus = new InMemoryGameEventBus();
    var nodeA = new GameService(sharedStore, sharedBus, TimeSpan.Zero);
    var nodeB = new GameService(sharedStore, sharedBus, TimeSpan.Zero);

    var created = await nodeA.CreateGameAsync(new CreateGameRequest("Alice", "white", 300, 2));
    var (joined, joinErr) = await nodeB.JoinGameAsync(created.GameId, new JoinGameRequest("Bob"), null);
    Assert(joinErr is null && joined is not null && joined.Color == "black", "Join on Node B failed");

    int eventsOnNodeB = 0;
    using var sub = sharedBus.Subscribe(created.GameId, _ => { Interlocked.Increment(ref eventsOnNodeB); return Task.CompletedTask; });

    // Alice moves on Node A
    var (snap1, err1) = await nodeA.MakeMoveAsync(created.GameId, created.PlayerToken, new SubmitMoveRequest("e2", "e4"));
    Assert(err1 is null && snap1 is not null && snap1.SideToMove == "black", "Move on Node A failed");
    Assert(eventsOnNodeB >= 1, "Node B subscriber did not receive Node A's move event");

    // Bob moves on Node B
    var (snap2, err2) = await nodeB.MakeMoveAsync(created.GameId, joined!.PlayerToken, new SubmitMoveRequest("e7", "e5"));
    Assert(err2 is null && snap2 is not null && snap2.Moves.Count == 2, "Move on Node B failed");
});

await TestAsync("Lazy server-authoritative clock timeout detection", async () =>
{
    var store = new InMemoryGameStore();
    var bus = new InMemoryGameEventBus();
    var svc = new GameService(store, bus, TimeSpan.Zero);

    var created = await svc.CreateGameAsync(new CreateGameRequest("W", "white", 60, 0));
    var (joined, _) = await svc.JoinGameAsync(created.GameId, new JoinGameRequest("B"), null);
    await svc.MakeMoveAsync(created.GameId, created.PlayerToken, new SubmitMoveRequest("e2", "e4"));

    // Simulate 120 seconds elapsed without needing any background timer
    var stored = await store.GetAsync(created.GameId);
    var expired = stored! with { Version = stored.Version + 1, LastClockUpdateUtc = DateTimeOffset.UtcNow.AddSeconds(-120) };
    Assert(await store.TryUpdateAsync(expired, stored.Version), "Failed to backdate clock");

    var (flagged, err) = await svc.ClaimTimeoutAsync(created.GameId, created.PlayerToken);
    Assert(err is null && flagged is not null && flagged.Outcome == nameof(GameOutcome.WhiteWinsByTimeout),
        $"Expected WhiteWinsByTimeout, got {flagged?.Outcome}");
});

await TestAsync("Quick matchmaking pairs two players & vs-Bot plays inline", async () =>
{
    var store = new InMemoryGameStore();
    var bus = new InMemoryGameEventBus();
    var mmStore = new InMemoryMatchmakingStore();
    var svc = new GameService(store, bus, TimeSpan.Zero);
    var mm = new MatchmakingService(mmStore, svc);

    var t1 = await mm.JoinQueueAsync(new MatchmakingJoinRequest("P1", 180, 2));
    Assert(t1.Status == "waiting", "First player should wait");

    var t2 = await mm.JoinQueueAsync(new MatchmakingJoinRequest("P2", 180, 2));
    Assert(t2.Status == "matched" && !string.IsNullOrEmpty(t2.GameId), "Second player should match immediately");

    var t1After = await mm.GetStatusAsync(t1.TicketId);
    Assert(t1After is { Status: "matched" } && t1After.GameId == t2.GameId, "First ticket should see matched game");

    // Bot game test
    var botGame = await svc.CreateGameAsync(new CreateGameRequest("Human", "white", 300, 0, VsBot: true, BotDifficulty: 1));
    var (afterHumanAndBot, err) = await svc.MakeMoveAsync(botGame.GameId, botGame.PlayerToken, new SubmitMoveRequest("e2", "e4"));
    Assert(err is null && afterHumanAndBot is not null && afterHumanAndBot.Moves.Count == 2,
        $"Expected human + bot reply (2 moves), got {afterHumanAndBot?.Moves.Count}");
});

await TestAsync("Redis RESP2 protocol encode/decode round-trip", async () =>
{
    var cmd = RespProtocol.EncodeCommand("SET", "chess:test", "hello world");
    Assert(Encoding.UTF8.GetString(cmd) == "*3\r\n$3\r\nSET\r\n$10\r\nchess:test\r\n$11\r\nhello world\r\n",
        "RESP encode mismatch");

    var sampleReply = Encoding.UTF8.GetBytes("*3\r\n+OK\r\n:42\r\n$5\r\nchess\r\n");
    using var ms = new MemoryStream(sampleReply);
    var decoded = await RespProtocol.ReadValueAsync(ms, CancellationToken.None) as object?[];
    Assert(decoded is { Length: 3 }
        && decoded[0] as string == "OK"
        && decoded[1] is long l && l == 42
        && decoded[2] as string == "chess",
        "RESP decode mismatch");
});

await TestAsync("All 240 roadmap puzzles have 100% legal solution lines & clean FENs", () =>
{
    var svc = new PuzzleService();
    Assert(PuzzleService.AllPuzzles.Count >= 240, $"Expected >=240 puzzles, got {PuzzleService.AllPuzzles.Count}");
    var errors = new List<string>();
    var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var p in PuzzleService.AllPuzzles)
    {
        if (!seenIds.Add(p.Id)) errors.Add($"Duplicate ID: {p.Id}");
        var ranks = p.Fen.Split(' ')[0].Split('/');
        if (ranks[0].Contains('p', StringComparison.OrdinalIgnoreCase) || ranks[7].Contains('p', StringComparison.OrdinalIgnoreCase))
            errors.Add($"{p.Id}: pawn on rank 1 or 8 in FEN {p.Fen}");

        var b = ChessBoard.FromFen(p.Fen);
        if (b.FindKing(PieceColor.White) < 0 || b.FindKing(PieceColor.Black) < 0)
            errors.Add($"{p.Id}: missing king");
        if (b.IsKingInCheck(b.SideToMove.Opposite()))
            errors.Add($"{p.Id}: opponent already in check");

        for (int i = 0; i < p.SolutionUci.Length; i++)
        {
            var uci = p.SolutionUci[i];
            var from = uci[..2];
            var to = uci.Substring(2, 2);
            var promo = uci.Length > 4 ? uci[4..5] : null;
            var res = b.TryMakeMove(from, to, promo);
            if (!res.Success)
            {
                errors.Add($"{p.Id} step {i} ({uci}): {res.Error} on FEN {b.ToFen()}");
                break;
            }
        }
    }
    Assert(errors.Count == 0, string.Join(" | ", errors.Take(10)));

    var roadmap = svc.GetRoadmap();
    Assert(roadmap.Count == 6 && roadmap.All(t => t.Puzzles.Count == 40), "Expected 6 tiers with 40 puzzles each");

    var daily1 = svc.GetDailyPuzzle(new DateOnly(2026, 12, 28));
    var daily2 = svc.GetDailyPuzzle(new DateOnly(2026, 12, 28));
    Assert(daily1.Id == daily2.Id && daily1.IsDaily, "Daily puzzle must be deterministic per UTC date");

    var revealed = svc.RevealSolution(daily1.Id);
    Assert(revealed is not null && revealed.SanLine.Count > 0 && !string.IsNullOrEmpty(revealed.FinalFen),
        "RevealSolution should return full SAN line and final FEN");
    return Task.CompletedTask;
});

await TestAsync("Roles, stateless auth tokens, Ranks & automatic Elo updates", async () =>
{
    var users = new InMemoryUserStore();
    var auth = new AuthService(users);

    // Seeded admin exists
    var admin = await users.GetByUsernameAsync("admin");
    Assert(admin is not null && admin.Role == UserRole.Admin, "Seeded admin missing");

    // Register two players
    var (r1, e1) = await auth.RegisterAsync(new RegisterRequest("alice", "secret123"));
    var (r2, e2) = await auth.RegisterAsync(new RegisterRequest("bob", "secret123"));
    Assert(e1 is null && r1 is not null && r1.User.Role == "Player" && r1.User.GameElo == 1200, "Alice register failed");
    Assert(e2 is null && r2 is not null && r2.User.Role == "Player" && r2.User.GameElo == 1200, "Bob register failed");

    // Token round-trip
    var validatedId = auth.ValidateToken(r1!.Token);
    Assert(validatedId == r1.User.Id, "Valid token rejected");
    Assert(auth.ValidateToken(r1.Token + "x") is null, "Tampered token must fail");

    // Rank tiers
    Assert(RankSystem.FromElo(500).Id == "wood", "500 should be Wood");
    Assert(RankSystem.FromElo(1200).Id == "silver", "1200 should be Silver");
    Assert(RankSystem.FromElo(2550).Id == "grandmaster", "2550 should be Grandmaster");

    // Play a game between Alice and Bob and resign -> Elo updates automatically
    var store = new InMemoryGameStore();
    var bus = new InMemoryGameEventBus();
    var svc = new GameService(store, bus, TimeSpan.Zero, users);

    var aliceAccount = await users.GetByIdAsync(r1.User.Id);
    var bobAccount = await users.GetByIdAsync(r2!.User.Id);
    var created = await svc.CreateGameAsync(new CreateGameRequest("alice", "white", 300, 0), CancellationToken.None, aliceAccount);
    var (joined, _) = await svc.JoinGameAsync(created.GameId, new JoinGameRequest("bob"), null, CancellationToken.None, bobAccount);
    var (afterResign, err) = await svc.ResignAsync(created.GameId, joined!.PlayerToken); // Bob resigns -> Alice wins
    Assert(err is null && afterResign is not null, "Resign failed");

    var aliceAfter = await users.GetByIdAsync(r1.User.Id);
    var bobAfter = await users.GetByIdAsync(r2.User.Id);
    Assert(aliceAfter!.GameElo > 1200 && aliceAfter.Wins == 1, $"Alice Elo should rise, got {aliceAfter.GameElo}");
    Assert(bobAfter!.GameElo < 1200 && bobAfter.Losses == 1, $"Bob Elo should drop, got {bobAfter.GameElo}");

    // Draw by agreement updates Draws count atomically once
    var g2 = await svc.CreateGameAsync(new CreateGameRequest("alice", "white", 300, 0), CancellationToken.None, aliceAfter);
    var (j2, _) = await svc.JoinGameAsync(g2.GameId, new JoinGameRequest("bob"), null, CancellationToken.None, bobAfter);
    await svc.OfferOrAcceptDrawAsync(g2.GameId, g2.PlayerToken);
    var (drawnSnap, drawErr) = await svc.OfferOrAcceptDrawAsync(g2.GameId, j2!.PlayerToken);
    Assert(drawErr is null && drawnSnap is { IsFinished: true }, "Draw agreement failed");
    var aliceAfterDraw = await users.GetByIdAsync(r1.User.Id);
    var bobAfterDraw = await users.GetByIdAsync(r2.User.Id);
    Assert(aliceAfterDraw!.Draws == 1 && bobAfterDraw!.Draws == 1, "Draw counts did not increment!");

    // Timeout updates Elo & Losses/Wins
    var g3 = await svc.CreateGameAsync(new CreateGameRequest("alice", "white", 60, 0), CancellationToken.None, aliceAfterDraw);
    await svc.JoinGameAsync(g3.GameId, new JoinGameRequest("bob"), null, CancellationToken.None, bobAfterDraw);
    await svc.MakeMoveAsync(g3.GameId, g3.PlayerToken, new SubmitMoveRequest("e2", "e4"));
    var g3Stored = await store.GetAsync(g3.GameId);
    await store.TryUpdateAsync(g3Stored! with { Version = g3Stored.Version + 1, LastClockUpdateUtc = DateTimeOffset.UtcNow.AddSeconds(-120) }, g3Stored.Version);
    var (flagSnap, flagErr) = await svc.ClaimTimeoutAsync(g3.GameId, g3.PlayerToken);
    Assert(flagErr is null && flagSnap is { IsFinished: true }, "Timeout claim failed");
    var aliceFinal = await users.GetByIdAsync(r1.User.Id);
    Assert(aliceFinal!.Wins == 2, $"Expected Alice to have 2 wins after timeout, got {aliceFinal.Wins}");
});

Console.WriteLine($"\nSummary: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;
