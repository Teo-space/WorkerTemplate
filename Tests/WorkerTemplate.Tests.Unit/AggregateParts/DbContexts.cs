using WorkerTemplate.Infrastructure.Persistence.EntityFramework.DbContexts;

namespace WorkerTemplate.Tests.Unit.AggregateParts;

public sealed record DbContexts : IDisposable
{
    public required StoreDbContext StoreDbContext { get; init; }

    public void Dispose()
    {
        StoreDbContext?.Dispose();
    }

    public void ChangeTrackerClear()
    {
        StoreDbContext?.ChangeTracker.Clear();
    }

}
