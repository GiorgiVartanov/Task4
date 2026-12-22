

namespace Task4.Models.Responses;

public sealed record MoveRulesResponse(IReadOnlyList<IReadOnlyList<string>> BeatenTitlesByMoveIndex);