using WorkerTemplate.Tests.Unit.Extensions;

public static class OrderFactory
{
    public static Order AddOrder(this DbContexts dbContexts, int orderId,
        DeliveryType deliveryType, OrderStatus orderStatus, bool isFinished, DateTime statusProcessed, bool isStatusReported)
    {
        Order order = new Order
        {
            OrderId = orderId,
            UserId = UserId,
            Email = Email,
            Date = DateTime.Today.AddDays(-10),
            DeliveryType = deliveryType,
            OrderStatus = orderStatus,
            IsFinished = isFinished,
            StatusProcessed = statusProcessed,
            IsStatusReported = isStatusReported,
        };

        dbContexts.StoreDbContext.AddAndSave(order);

        return order;
    }
}
