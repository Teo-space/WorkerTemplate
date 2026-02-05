using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkerTemplate.Core.BackgroundServices.Implementations;
using WorkerTemplate.Core.Interfaces.BackgroundServices;
using WorkerTemplate.Core.Interfaces.Settings;
using WorkerTemplate.Core.Interfaces.Worker;

namespace WorkerTemplate.Core.BackgroundServices;

public static class ServicesDependencyInjection
{
    public static IHostApplicationBuilder AddBackgroundServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddBackgroundServices(builder.Configuration);

        return builder;
    }

    public static IServiceCollection AddBackgroundServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSettings(configuration);

        services.AddScopedHostedService<IOrderBackgroundService, OrderBackgroundService>(IsWork: true);

        return services;
    }

    public static void AddSettings(this IServiceCollection services, IConfiguration configuration)
    {
        {
            IConfigurationSection section = configuration.GetSection(nameof(OrderWorkerServiceSettings));

            services.AddOptions<OrderWorkerServiceSettings>().Bind(section);
        }
        {
            //other settings
        }
    }

    internal static IServiceCollection AddScopedHostedService<TInterface, TService>(this IServiceCollection services,
        bool IsWork = true)
        where TInterface : class, IScopedService
        where TService : class, TInterface
    {
        services.AddScoped<TInterface, TService>();

        services.AddHostedService<BaseScopedService<TInterface, TService>>((IServiceProvider serviceProvider) =>
        {
            ILogger<TService> logger = serviceProvider.GetRequiredService<ILogger<TService>>();

            return new BaseScopedService<TInterface, TService>(serviceProvider, logger, IsWork);
        });

        return services;
    }
}
