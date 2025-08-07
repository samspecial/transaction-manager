namespace FirstAlly.TransactionManager.Domain.Events;

public class ApiRequestLogCreatedEvent(ApiRequestLog item) : BaseEvent
{
    public ApiRequestLog Item { get; } = item;
}
