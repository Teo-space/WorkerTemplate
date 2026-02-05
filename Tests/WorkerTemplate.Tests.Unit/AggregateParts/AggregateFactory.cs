using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WorkerTemplate.Core.BackgroundServices.Implementations;
using WorkerTemplate.Core.Interfaces.BackgroundServices;
using WorkerTemplate.Core.Interfaces.Infrastructure.Services;
using WorkerTemplate.Core.Interfaces.Settings;
using WorkerTemplate.Core.Services;
using WorkerTemplate.Infrastructure.Persistence;
using WorkerTemplate.Infrastructure.Persistence.EntityFramework.DbContexts;
using WorkerTemplate.Infrastructure.Services;

namespace WorkerTemplate.Tests.Unit.AggregateParts;

public static class AggregateFactory
{
    public static Aggregate<T> Create<T>(bool useInMemoryDatabase) where T : class
    {
        IServiceCollection services = new ServiceCollection();

        {
            services.AddLogging();

            services.AddTestDbContexts(useInMemoryDatabase);
            services.AddRepositories();

            services.AddInfrastructureServices();
            services.AddServices();

            services.AddSettings();
            services.AddBackgroundServices();
        }

        Mocks mocks = services.GetMocks();

        IServiceProvider serviceProvider = services.BuildServiceProvider();
        IServiceScope serviceScope = serviceProvider.CreateScope();
        IServiceProvider scopeServiceProvider = serviceScope.ServiceProvider;

        T service = scopeServiceProvider.GetRequiredService<T>();

        return new Aggregate<T>
        {
            ServiceProvider = scopeServiceProvider,
            ServiceScope = serviceScope,
            Service = service,
            DbContexts = serviceScope.GetDbContexts(),
            Mocks = mocks
        };
    }

    public static void AddBackgroundServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderBackgroundService, OrderBackgroundService>();

        //
    }

    public static void AddSettings(this IServiceCollection services)
    {
        {
            OrderWorkerServiceSettings settings = new OrderWorkerServiceSettings
            {
                IsWork = true,
                RepeatDelayMilliSeconds = 1000,
                BatchSize = 100,
            };

            IOptions<OrderWorkerServiceSettings> options = Options.Create(settings);

            services.AddScoped(sp => options);
        }
        {
            //other settings
        }
    }

    public static Mocks GetMocks(this IServiceCollection services)
    {
        Mocks mocks = new Mocks
        {
            EmailNotificationSenderServiceMock = new Mock<IEmailNotificationSenderService>(),

        };
        {
            services.AddScoped(x => mocks.EmailNotificationSenderService);

        }

        return mocks;
    }

    public static DbContexts GetDbContexts(this IServiceScope serviceScope)
    {
        return new DbContexts
        {
            StoreDbContext = serviceScope.GetRequiredDbContext<StoreDbContext>(),

        };
    }

    public static void AddTestDbContexts(this IServiceCollection services, bool useInMemoryDatabase)
    {
        services.AddTestDbContext<StoreDbContext>(useInMemoryDatabase);
    }

    public static void AddTestDbContext<TDbContext>(this IServiceCollection services, bool useInMemoryDatabase)
        where TDbContext : DbContext
    {
        if (useInMemoryDatabase)
        {
            services.AddDbContext<TDbContext>(options => options.UseInMemoryDatabase($"Db_{Guid.NewGuid()}"));
        }
        else
        {
            services.AddDbContext<TDbContext>(options => options.UseTestDb());
        }
    }

    public static TDbContext GetRequiredDbContext<TDbContext>(this IServiceScope serviceScope)
        where TDbContext : DbContext
    {
        TDbContext DbContext = serviceScope.ServiceProvider.GetRequiredService<TDbContext>();

        DbContext.Database.EnsureCreated();

        return DbContext;
    }

}
