using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkerTemplate.Core.Interfaces.Infrastructure.Repositories;
using WorkerTemplate.Infrastructure.Persistence.EntityFramework.DbContexts;
using WorkerTemplate.Infrastructure.Persistence.Repositories;

namespace WorkerTemplate.Infrastructure.Persistence;

public static class DependencyInjection
{

    public static IHostApplicationBuilder AddPersistence(this IHostApplicationBuilder builder)
    {
        builder.Services.AddPersistence(builder.Configuration);

        return builder;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StoreDbContext>(options => options
            .UseSqlServer(configuration
            .GetConnectionString(ConnectionNames.Store)));

        services.AddRepositories();

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IOrderServiceRepository, OrderServiceRepository>();

        return services;
    }
}
