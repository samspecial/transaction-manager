namespace FirstAlly.TransactionManager.Application.Common.Interfaces;
using FirstAlly.TransactionManager.Domain.Entities;

public interface IApplicationDbContext
{
    DbSet<ApiRequestLog> ApiRequestLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
