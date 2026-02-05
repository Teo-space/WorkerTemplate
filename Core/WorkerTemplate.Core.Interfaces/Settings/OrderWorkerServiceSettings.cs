namespace WorkerTemplate.Core.Interfaces.Settings;

public sealed record OrderWorkerServiceSettings
{
    public bool IsWork { get; init; } = true;

    public int BatchSize { get; init; } = 100;

    public int RepeatDelayMilliSeconds { get; init; } = 10 * 1000;
}
