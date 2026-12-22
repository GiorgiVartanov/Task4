

namespace Task4.Services.FairPlay;

public interface IHmacCommitmentCalculator
{
    string Calculate(byte[] key, int computerMoveIndex, string computerMoveTitle);

}