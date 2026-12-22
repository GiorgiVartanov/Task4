

namespace Task4.Services.Helper;

public interface IHelperRequestLimiter
{
    bool TryAcquire(string partitionKey);

}