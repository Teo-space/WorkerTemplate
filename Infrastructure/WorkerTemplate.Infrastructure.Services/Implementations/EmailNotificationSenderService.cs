using WorkerTemplate.Core.Domain.Entities.Store;
using WorkerTemplate.Core.Interfaces.Infrastructure.Services;

namespace WorkerTemplate.Infrastructure.Services.Implementations;

internal sealed record EmailNotificationSenderService : IEmailNotificationSenderService
{
    public async Task SendOrderStatusChangedToDeliveredNotification(Order order)
    {
        //реализация отправки письма с уведомлением на почту
    }

    public async Task SendOrderStatusChangedToCancelledNotification(Order order)
    {
        //реализация отправки письма с уведомлением на почту
    }

    public async Task SendOrderStatusChangedToReceivedNotification(Order order)
    {
        //реализация отправки письма с уведомлением на почту
    }

}
