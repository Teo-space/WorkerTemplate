namespace WorkerTemplate.Core.Domain.Enums;

public enum OrderStatus
{
    None = 0,

    InWork = 1,

    Delivering = 2,

    Delivered = 3,

    Received = 100,

    Cancelled = 1000,

    Finished = 10000
}
