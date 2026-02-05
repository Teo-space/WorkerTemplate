namespace WorkerTemplate.Tests.Unit.Services.OrderBackgroundServiceTests;

public sealed record OrderBackgroundServiceProcessTaskTests : BaseTest<IOrderBackgroundService>
{
    [Fact]
    public async Task Ok()
    {
        DateTime now = DateTime.Now;

        {
            //Игнорируется в запросе в репозитории
            DbContexts.AddOrder(1001, DeliveryType.Storehouse, OrderStatus.InWork, false, now.AddMinutes(-11), false);
            //Не обрабатывается
            DbContexts.AddOrder(1002, DeliveryType.Storehouse, OrderStatus.Delivering, false, now.AddMinutes(-12), false);
            //3 заказа должны быть обработаны воркером
            DbContexts.AddOrder(1003, DeliveryType.Storehouse, OrderStatus.Delivered, false, now.AddMinutes(-13), false);
            DbContexts.AddOrder(1004, DeliveryType.Storehouse, OrderStatus.Received, false, now.AddMinutes(-14), false);
            DbContexts.AddOrder(1005, DeliveryType.Storehouse, OrderStatus.Cancelled, false, now.AddMinutes(-15), false);
            //Игнорируется в запросе в репозитории
            DbContexts.AddOrder(1006, DeliveryType.Storehouse, OrderStatus.Finished, true, now.AddMinutes(-16), true);
        }

        //Исключая orderId = 1006 где (isFinished = true, isStatusReported = true) Count = 5
        DbContexts.StoreDbContext.Orders.Count(x => x.IsStatusReported == false).ShouldBe(5);
        //даты все в прошедшем времени
        DbContexts.StoreDbContext.Orders.Count(x => x.StatusProcessed <= now).ShouldBe(6);

        await Service.ProcessTask(CancellationToken.None);

        //Количество заказов со флагом IsStatusReported = true становится 1 + 3
        DbContexts.StoreDbContext.Orders.Count(x => x.IsStatusReported).ShouldBe(4);
        //3 обработанных заказа меняют дату StatusProcessed
        DbContexts.StoreDbContext.Orders.Count(x => x.StatusProcessed >= now).ShouldBe(3);
    }
}
