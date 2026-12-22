using Task4.Models.Rounds;

namespace Task4.Models.Helper;

public sealed record RecentRound(
    string PlayerMoveTitle,
    string ComputerMoveTitle,
    RoundOutcome Outcome);
