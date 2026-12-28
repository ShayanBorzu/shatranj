# ScaleChess — Scalable Real-Time Chess Site in C# (.NET 10)

A clean, zero-external-dependency C# chess web application built for both simplicity and horizontal scalability.

## Features
- **Full FIDE Chess Engine (`Chess.Engine`)**: Legal move generation, pin & check detection, castling, en passant, pawn promotion, checkmate, stalemate, 50-move rule, threefold repetition, insufficient material, FEN, SAN move notation, and Perft verification.
- **Built-in C# Chess Bot**: Fast alpha-beta negamax AI (3 difficulty levels) with bounded CPU budgets so web threads are never starved.
- **Real-Time Multiplayer & Spectators**: Native ASP.NET Core WebSockets with automatic reconnect, invite links (`/game/{id}`), live public game lobby, quick matchmaking queue, draw offers, resignations, and server-authoritative chess clocks.
- **Horizontally Scalable Architecture**:
  - **Stateless Web Nodes**: Every game is serialized as compact FEN + metadata in `IGameStore`. Players authenticate per game via opaque `X-Player-Token` headers, so requests can land on any node without sticky sessions.
  - **Optimistic Concurrency (CAS)**: `IGameStore.TryUpdateAsync` uses versioned Compare-And-Swap (atomic Lua script in Redis) to prevent split-brain/race conditions on simultaneous moves.
  - **Cross-Node WebSocket Fan-Out**: `IGameEventBus` decouples move processing from WebSocket broadcasting. In multi-node mode, a single multiplexed Redis `PSUBSCRIBE` connection fans out moves across all nodes.
  - **Zero Per-Game Clock Timers**: Remaining clock time is computed lazily from `LastClockUpdateUtc`, meaning 100,000 concurrent games require zero background timer threads.
  - **Rate Limiting & Health Checks**: Per-IP fixed-window rate limiting on write endpoints plus `/health/live` and `/health/ready` probes.

## Quick Start (Local Single Node)

```bash
dotnet run --project src/Chess.Web
```

Then open the printed `http://localhost:xxxx` URL in your browser (or open two tabs to test live multiplayer!).

## Run Automated Tests

```bash
dotnet run --project src/Chess.Tests
```

## Horizontal Multi-Node Deployment (Docker Compose + Redis + Nginx)

```bash
docker compose up --build --scale chess-web=3
```

Open `http://localhost:8080`. All 3 stateless C# web nodes share game state, matchmaking, and real-time WebSocket updates through Redis (`REDIS_HOST=redis`).
