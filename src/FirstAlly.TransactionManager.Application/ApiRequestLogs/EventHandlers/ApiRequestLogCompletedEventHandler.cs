namespace FirstAlly.TransactionManager.Application.ApiRequestLogs.EventHandlers;
using Microsoft.Extensions.Logging;
using FirstAlly.TransactionManager.Domain.Events;

public class ApiRequestLogCompletedHandler(ILogger<ApiRequestLogCompletedHandler> logger) : INotificationHandler<ApiRequestLogCompletedEvent>
{
    private readonly ILogger<ApiRequestLogCompletedHandler> logger = logger;

    public Task Handle(ApiRequestLogCompletedEvent notification, CancellationToken cancellationToken)
    {
        this.logger.LogInformation("FirstAlly.TransactionManager Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
