using WorkerTemplate.Core.Interfaces.Infrastructure.Services;

namespace WorkerTemplate.Tests.Unit.AggregateParts;

public sealed record Mocks
{
    public Mock<IEmailNotificationSenderService> EmailNotificationSenderServiceMock { get; init; }
    public IEmailNotificationSenderService EmailNotificationSenderService => EmailNotificationSenderServiceMock.Object;
}
