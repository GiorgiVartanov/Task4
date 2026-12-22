using Task4.Services.Rules;
using Task4.Models.Rounds;
using Task4.Models.Responses;
using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using Task4.Constants;

namespace Task4.Services.FairPlay;

public sealed class FairRoundService(IMemoryCache memoryCache, IGameRulesService gameRulesService, IHmacCommitmentCalculator hmacCommitmentCalculator) : IFairRoundService
{
    public StartRoundResponse Start(IReadOnlyList<string> moveTitles)
    {
        var computerMoveIndex = RandomNumberGenerator.GetInt32(moveTitles.Count);
        var key = RandomNumberGenerator.GetBytes(FairPlayConstants.KeySizeBytes);
        var computerMoveTitle = moveTitles[computerMoveIndex];
        var commitment = hmacCommitmentCalculator.Calculate(key, computerMoveIndex, computerMoveTitle);
        var roundId = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(24));
        var pendingRound = new PendingRound(key, computerMoveIndex, moveTitles.ToArray(), commitment);
        memoryCache.Set(roundId, pendingRound, TimeSpan.FromMinutes(FairPlayConstants.PendingRoundLifetimeMinutes));

        return new StartRoundResponse(roundId, commitment, FairPlayConstants.AlgorithmName);
    }
    public RevealRoundResponse? Reveal(string roundId, int playerMoveIndex)
    {
        if (!memoryCache.TryGetValue<PendingRound>(roundId, out var pendingRound) || pendingRound is null) return null;
        if (playerMoveIndex < 0 || playerMoveIndex >= pendingRound.MoveTitles.Count) throw new ArgumentOutOfRangeException(nameof(playerMoveIndex));
        memoryCache.Remove(roundId);
        var computerMoveTitle = pendingRound.MoveTitles[pendingRound.ComputerMoveIndex];
        var outcome = gameRulesService.GetOutcome(playerMoveIndex, pendingRound.ComputerMoveIndex, pendingRound.MoveTitles.Count);

        return new RevealRoundResponse(pendingRound.ComputerMoveIndex, computerMoveTitle, outcome, Convert.ToHexStringLower(pendingRound.Key), $"{pendingRound.ComputerMoveIndex}:{computerMoveTitle}", pendingRound.Commitment);
    }

}