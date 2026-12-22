using Task4.Models.Rounds;

namespace Task4.Models.Responses;

public sealed record RevealRoundResponse(int ComputerMoveIndex, string ComputerMoveTitle, RoundOutcome Outcome, string KeyHex, string CommittedMessage, string Commitment);