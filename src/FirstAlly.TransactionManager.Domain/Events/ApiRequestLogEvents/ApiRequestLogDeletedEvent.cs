namespace FirstAlly.TransactionManager.Domain.Events;

public class ApiRequestLogDeletedEvent(ApiRequestLog item) : BaseEvent
{
    public ApiRequestLog Item { get; } = item;
}
