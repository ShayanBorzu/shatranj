using Chess.Web.Infrastructure;
using Chess.Web.Models;

namespace Chess.Web.Services;

public sealed class MatchmakingService(IMatchmakingStore store, GameService gameService)
{
    public async Task<MatchResult> JoinQueueAsync(MatchmakingJoinRequest req, CancellationToken ct = default)
    {
        int timeSec = Math.Clamp(req.TimeSeconds, 60, 1800);
        int incSec = Math.Clamp(req.IncrementSeconds, 0, 30);
        string bucket = $"{timeSec}+{incSec}";
        string name = GameService.SanitizeName(req.PlayerName, "Player");
        string myToken = GameService.GenerateToken();
        string myTicketId = GameService.GenerateShortId();

        var opponent = await store.TryPopWaitingAsync(bucket, ct);
        if (opponent is not null)
        {
            bool opponentIsWhite = Random.Shared.Next(2) == 0;
            var game = await gameService.CreateMatchedGameAsync(
                whiteName: opponentIsWhite ? opponent.PlayerName : name,
                whiteToken: opponentIsWhite ? opponent.PlayerToken : myToken,
                blackName: opponentIsWhite ? name : opponent.PlayerName,
                blackToken: opponentIsWhite ? myToken : opponent.PlayerToken,
                timeSec: timeSec,
                incSec: incSec,
                ct: ct);

            var opponentResult = new MatchResult(
                "matched",
                opponent.TicketId,
                game.Id,
                opponent.PlayerToken,
                opponentIsWhite ? "white" : "black");
            await store.SaveTicketResultAsync(opponent.TicketId, opponentResult, ct);

            var myResult = new MatchResult(
                "matched",
                myTicketId,
                game.Id,
                myToken,
                opponentIsWhite ? "black" : "white");
            await store.SaveTicketResultAsync(myTicketId, myResult, ct);
            return myResult;
        }

        var ticket = new MatchTicket(myTicketId, name, myToken, timeSec, incSec, DateTimeOffset.UtcNow);
        var waiting = new MatchResult("waiting", myTicketId);
        await store.SaveTicketResultAsync(myTicketId, waiting, ct);
        await store.PushWaitingAsync(bucket, ticket, ct);
        return waiting;
    }

    public Task<MatchResult?> GetStatusAsync(string ticketId, CancellationToken ct = default) =>
        store.GetTicketResultAsync(ticketId, ct);
}
