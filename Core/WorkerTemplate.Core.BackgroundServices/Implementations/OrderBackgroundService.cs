using Microsoft.Extensions.Options;
using WorkerTemplate.Core.Domain.Entities.Store;
using WorkerTemplate.Core.Domain.Enums;
using WorkerTemplate.Core.Interfaces.BackgroundServices;
using WorkerTemplate.Core.Interfaces.Infrastructure.Repositories;
using WorkerTemplate.Core.Interfaces.Infrastructure.Services;
using WorkerTemplate.Core.Interfaces.Settings;

namespace WorkerTemplate.Core.BackgroundServices.Implementations;

internal sealed record OrderBackgroundService
(
    IOptions<OrderWorkerServiceSettings> OptionsSettings,

    IOrderServiceRepository OrderServiceRepository,

    IEmailNotificationSenderService EmailNotificationSenderService
)
    : IOrderBackgroundService
{
    public bool IsWork => Settings.IsWork;
    public int RepeatDelayMilliSeconds => Settings.RepeatDelayMilliSeconds;

    private readonly OrderWorkerServiceSettings Settings = OptionsSettings.Value
        ?? throw new Exception("Не заданы OrderWorkerServiceSettings");

    public async Task ProcessTask(CancellationToken stoppingToken)
    {
        IReadOnlyList<Order> ordersForProcessing = await OrderServiceRepository.GetNotProcessedOrdersForUpdate(Settings.BatchSize);

        foreach (Order order in ordersForProcessing)
        {
            if (order.IsStatusReported == false)
            {
                if (order.OrderStatus == OrderStatus.Delivered)
                {
                    await EmailNotificationSenderService.SendOrderStatusChangedToDeliveredNotification(order);

                    order.IsStatusReported = true;
                }

                if (order.OrderStatus == OrderStatus.Received)
                {
                    await EmailNotificationSenderService.SendOrderStatusChangedToReceivedNotification(order);

                    order.IsStatusReported = true;
                }

                if (order.OrderStatus == OrderStatus.Cancelled)
                {
                    await EmailNotificationSenderService.SendOrderStatusChangedToCancelledNotification(order);

                    order.IsStatusReported = true;
                }

                if (order.IsStatusReported == true)
                {
                    order.StatusProcessed = DateTime.Now;

                    await OrderServiceRepository.Save();
                }
            }
        }
    }
}
