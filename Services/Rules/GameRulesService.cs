using Task4.Models.Rounds;
using Task4.Constants;

namespace Task4.Services.Rules;

public sealed class GameRulesService : IGameRulesService
{
    public RoundOutcome GetOutcome(int playerMoveIndex, int computerMoveIndex, int moveCount)
    {
        if (moveCount < GameConstants.MinimumMoveCount || moveCount % 2 == 0 || playerMoveIndex < 0 || playerMoveIndex >= moveCount || computerMoveIndex < 0 || computerMoveIndex >= moveCount)
        {
            throw new ArgumentOutOfRangeException(nameof(playerMoveIndex));
        }
        if (playerMoveIndex == computerMoveIndex) return RoundOutcome.Draw;
        var relativeMoveIndex = (playerMoveIndex - computerMoveIndex + moveCount) % moveCount;

        return relativeMoveIndex <= (moveCount - 1) / 2 ? RoundOutcome.Win : RoundOutcome.Lose;
    }
    public IReadOnlyList<string> GetBeatenTitles(int moveIndex, IReadOnlyList<string> moveTitles)
    {
        var movesBeatenByIndex = Enumerable.Range(1, (moveTitles.Count - 1) / 2);

        return movesBeatenByIndex.Select(distance => moveTitles[(moveIndex - distance + moveTitles.Count) % moveTitles.Count]).ToArray();
    }

}