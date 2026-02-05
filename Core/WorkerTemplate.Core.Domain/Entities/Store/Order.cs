using WorkerTemplate.Core.Domain.Enums;

namespace WorkerTemplate.Core.Domain.Entities.Store;

public sealed record Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }
    public string Email { get; set; }

    public DateTime Date { get; set; }

    public DeliveryType DeliveryType { get; set; }

    /// <summary>
    /// При поднятии флага заказ уходит в архив
    /// </summary>
    public bool IsFinished { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public DateTime StatusProcessed { get; set; }

    /// <summary>
    /// При смене статуса сбрасываем флаг
    /// </summary>
    public bool IsStatusReported { get; set; }
}
