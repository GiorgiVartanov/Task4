

namespace Task4.Models.Requests;

public sealed record RemoveMovesRequest(IReadOnlyList<string>? MoveTitles, int MoveIndex);