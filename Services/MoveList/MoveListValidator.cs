using Task4.Constants;

namespace Task4.Services.MoveList;

public sealed class MoveListValidator : IMoveListValidator
{
    public string? Validate(IReadOnlyList<string>? moveTitles)
    {
        if (moveTitles is null || moveTitles.Count < GameConstants.MinimumMoveCount) return "At least 3 moves are required.";
        if (moveTitles.Count % 2 == 0) return "The number of moves must be odd.";
        if (moveTitles.Any(moveTitle => string.IsNullOrWhiteSpace(moveTitle))) return "Move titles cannot be empty.";
        if (moveTitles.Any(moveTitle => moveTitle.Trim().Length > GameConstants.MoveTitleMaxLength))
        {
            return $"Move titles must be at most {GameConstants.MoveTitleMaxLength} characters.";
        }
        if (moveTitles.Select(moveTitle => moveTitle.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != moveTitles.Count)
        {
            return "Move titles must be unique.";
        }

        return null;
    }

}