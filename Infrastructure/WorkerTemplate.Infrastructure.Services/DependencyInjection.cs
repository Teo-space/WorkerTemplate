using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkerTemplate.Core.Interfaces.Infrastructure.Services;
using WorkerTemplate.Infrastructure.Services.Implementations;

namespace WorkerTemplate.Infrastructure.Services;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddInfrastructureServices();

        return builder;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddTransient<IEmailNotificationSenderService, EmailNotificationSenderService>();

        return services;
    }
}
