namespace WorkerTemplate.Core.Interfaces.Worker;

public interface IScopedService
{
    //Включен
    public bool IsWork { get; }

    /// <summary>
    /// Интервал запуска в милисекундах
    /// </summary>
    public int RepeatDelayMilliSeconds { get; }

    //Обработка задачи
    Task ProcessTask(CancellationToken stoppingToken);
}
