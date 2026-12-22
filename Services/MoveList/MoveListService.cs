using Task4.Constants;

namespace Task4.Services.MoveList;

public sealed class MoveListService(IMoveTitleGenerator moveTitleGenerator) : IMoveListService
{
    public IReadOnlyList<string> AddPair(IReadOnlyList<string> moveTitles)
    {
        var updatedMoveTitles = moveTitles.ToList();
        updatedMoveTitles.Add(moveTitleGenerator.Pick(updatedMoveTitles));
        updatedMoveTitles.Add(moveTitleGenerator.Pick(updatedMoveTitles));

        return updatedMoveTitles;
    }
    public IReadOnlyList<string>? RemovePair(IReadOnlyList<string> moveTitles, int moveIndex)
    {
        if (moveTitles.Count - 2 < GameConstants.MinimumMoveCount || moveIndex < 0 || moveIndex >= moveTitles.Count) return null;
        var updatedMoveTitles = moveTitles.ToList();
        var nextMoveIndex = (moveIndex + 1) % updatedMoveTitles.Count;
        var indexesToRemove = new[] {
 moveIndex, nextMoveIndex
}
       ;
        foreach (var moveIndexToRemove in indexesToRemove.OrderByDescending(moveIndex => moveIndex))
        {
            updatedMoveTitles.RemoveAt(moveIndexToRemove);

        }

        return updatedMoveTitles;
    }

}