using System.Threading.RateLimiting;

namespace Task4.Services.Helper;

public sealed class HelperRequestLimiter : IHelperRequestLimiter, IDisposable
{
    private readonly PartitionedRateLimiter<string> partitionedRateLimiter = PartitionedRateLimiter.Create<string, string>(partitionKey => RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = 10,
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0,
        AutoReplenishment = true
    }
   ));
    public bool TryAcquire(string partitionKey)
    {
        using var lease = partitionedRateLimiter.AttemptAcquire(partitionKey);

        return lease.IsAcquired;
    }
    public void Dispose()
    {
        partitionedRateLimiter.Dispose();

    }

}