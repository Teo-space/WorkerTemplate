using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace WorkerTemplate.Core.Services;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddServices();

        return builder;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        //Сервисы с бизнес логикой

        return services;
    }
}
