using Task4.Models.Rounds;
using Task4.Services.Rules;
using System.Text.Json;
using Task4.Constants;

namespace Task4.Services.Helper;

public sealed class MoveHelperTools(IGameRulesService gameRulesService) : IMoveHelperTools
{
    public object Execute(string toolName, JsonElement arguments, IReadOnlyList<string> moveTitles)
    {
        var requestedMoveTitle = toolName == HelperConstants.DoesMoveBeatToolName ? arguments.GetProperty(HelperConstants.FirstMoveTitleArgumentName).GetString() : arguments.GetProperty(HelperConstants.MoveTitleArgumentName).GetString();
        var requestedMoveIndex = FindMoveIndex(requestedMoveTitle, moveTitles);
        if (requestedMoveIndex < 0) return CreateUnknownMoveError(requestedMoveTitle, moveTitles);
        if (toolName == HelperConstants.DoesMoveBeatToolName) return DoesMoveBeat(requestedMoveIndex, arguments, moveTitles);
        if (toolName == HelperConstants.MovesBeatenByToolName)
        {
            return new
            {
                move = moveTitles[requestedMoveIndex],
                moves = gameRulesService.GetBeatenTitles(requestedMoveIndex, moveTitles)
            }
           ;

        }

        return new
        {
            move = moveTitles[requestedMoveIndex],
            moves = GetMovesThatBeat(requestedMoveIndex, moveTitles)
        }
       ;

    }
    private object DoesMoveBeat(int firstMoveIndex, JsonElement arguments, IReadOnlyList<string> moveTitles)
    {
        var secondMoveTitle = arguments.GetProperty(HelperConstants.SecondMoveTitleArgumentName).GetString();
        var secondMoveIndex = FindMoveIndex(secondMoveTitle, moveTitles);
        if (secondMoveIndex < 0) return CreateUnknownMoveError(secondMoveTitle, moveTitles);

        return new
        {
            firstMove = moveTitles[firstMoveIndex],
            secondMove = moveTitles[secondMoveIndex],
            beats = gameRulesService.GetOutcome(firstMoveIndex, secondMoveIndex, moveTitles.Count) == RoundOutcome.Win
        }
       ;

    }
    private IReadOnlyList<string> GetMovesThatBeat(int moveIndex, IReadOnlyList<string> moveTitles)
    {
        return Enumerable.Range(0, moveTitles.Count).Where(candidateMoveIndex => candidateMoveIndex != moveIndex && gameRulesService.GetOutcome(candidateMoveIndex, moveIndex, moveTitles.Count) == RoundOutcome.Win).Select(candidateMoveIndex => moveTitles[candidateMoveIndex]).ToArray();
    }
    private static int FindMoveIndex(string? moveTitle, IReadOnlyList<string> moveTitles)
    {
        if (moveTitle is null) return -1;

        return Enumerable.Range(0, moveTitles.Count).FirstOrDefault(moveIndex => string.Equals(moveTitles[moveIndex].Trim(), moveTitle.Trim(), StringComparison.OrdinalIgnoreCase), -1);
    }
    private static object CreateUnknownMoveError(string? moveTitle, IReadOnlyList<string> moveTitles)
    {
        return new
        {
            error = $"No move titled '{moveTitle}'. Available moves: {string.Join(", ", moveTitles)}"
        }
       ;

    }

}