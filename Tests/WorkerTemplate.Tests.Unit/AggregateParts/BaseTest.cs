namespace WorkerTemplate.Tests.Unit.AggregateParts;

public abstract record BaseTest<TService>(bool useInMemoryDatabase = false) where TService : class
{
    protected Aggregate<TService> Aggregate { get; init; } = AggregateFactory.Create<TService>(useInMemoryDatabase);

    protected TService Service => Aggregate.Service;
    protected DbContexts DbContexts => Aggregate.DbContexts;
    protected Mocks Mocks => Aggregate.Mocks;

}
