

namespace Task4.Models.Rounds;

public sealed record PendingRound(byte[] Key, int ComputerMoveIndex, IReadOnlyList<string> MoveTitles, string Commitment);