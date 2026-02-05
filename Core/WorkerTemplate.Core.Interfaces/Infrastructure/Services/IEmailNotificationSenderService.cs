using WorkerTemplate.Core.Domain.Entities.Store;

namespace WorkerTemplate.Core.Interfaces.Infrastructure.Services;

public interface IEmailNotificationSenderService
{
    public Task SendOrderStatusChangedToDeliveredNotification(Order order);

    public Task SendOrderStatusChangedToCancelledNotification(Order order);

    public Task SendOrderStatusChangedToReceivedNotification(Order order);

}
