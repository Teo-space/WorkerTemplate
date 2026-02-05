using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkerTemplate.Core.Interfaces.Worker;

namespace WorkerTemplate.Core.BackgroundServices;

public class BaseScopedService<TInterface, TService>
(
    IServiceProvider ServiceProvider,
    ILogger<TService> Logger,
    bool IsWork
)
    : BackgroundService
    where TInterface : class, IScopedService
    where TService : TInterface
{
    private const int AfterErrorDelay = 60 * 1000;

    private const int MinRepeatDelay = 100;

    private readonly string ServiceName = typeof(TService).Name;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (stoppingToken.IsCancellationRequested == false)
        {
            using var scope = Logger.BeginScope(new Dictionary<string, string>
            {
                { "Module", ServiceName }
            });

            try
            {
                //Цикл корректного выполнения задач
                while (stoppingToken.IsCancellationRequested == false)
                {
                    using IServiceScope serviceScope = ServiceProvider.CreateScope();

                    TInterface service = serviceScope.ServiceProvider.GetRequiredService<TInterface>();

                    if (IsWork && service.IsWork)
                    {
                        Logger.LogInformation("Старт выполнения сервиса {ServiceName}", ServiceName);

                        await service.ProcessTask(stoppingToken);

                        Logger.LogInformation("Завершение выполнения сервиса {ServiceName}", ServiceName);
                    }

                    //Ожидание перед повтором выполнении задачи
                    await Task.Delay(Math.Max(MinRepeatDelay, service.RepeatDelayMilliSeconds), stoppingToken);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Необработанная ошибка сервиса {ServiceName}", ServiceName);
            }

            //Ожидание при некорректной работе сервиса
            await Task.Delay(AfterErrorDelay, stoppingToken);
        }
    }
}
