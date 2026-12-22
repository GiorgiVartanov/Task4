using Task4.Constants;

namespace Task4.Services.MoveList;

public sealed class MoveTitleGenerator(Random randomGenerator) : IMoveTitleGenerator
{
    public IReadOnlyList<string> RandomMoveList
    {
        get;

    }
    = RandomMoveNames.All;
    public string Pick(IReadOnlyList<string> currentTitles)
    {
        var unusedMoveTitles = RandomMoveList.Where(moveTitle => !currentTitles.Contains(moveTitle, StringComparer.OrdinalIgnoreCase)).ToArray();
        var availableMoveTitles = unusedMoveTitles.Length > 0 ? unusedMoveTitles : new[] {
 CreateUniqueFallbackTitle(currentTitles)
}
       ;

        return availableMoveTitles[randomGenerator.Next(availableMoveTitles.Length)];
    }
    private static string CreateUniqueFallbackTitle(IReadOnlyList<string> currentTitles)
    {
        var suffix = 1;
        string title;
        do
        {
            title = $"Move {suffix++}";

        }
        while (currentTitles.Contains(title, StringComparer.OrdinalIgnoreCase));

        return title;
    }

}