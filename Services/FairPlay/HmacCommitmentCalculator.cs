using System.Security.Cryptography;
using System.Text;

namespace Task4.Services.FairPlay;

public sealed class HmacCommitmentCalculator : IHmacCommitmentCalculator
{
    public string Calculate(byte[] key, int computerMoveIndex, string computerMoveTitle)
    {
        var committedMessage = $"{computerMoveIndex}:{computerMoveTitle}";
        var messageBytes = Encoding.UTF8.GetBytes(committedMessage);

        return Convert.ToHexStringLower(HMACSHA256.HashData(key, messageBytes));
    }

}