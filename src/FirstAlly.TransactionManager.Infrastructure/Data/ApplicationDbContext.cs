namespace FirstAlly.TransactionManager.Infrastructure.Data;
using System.Reflection;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using FirstAlly.TransactionManager.Application.Common.Interfaces;
using FirstAlly.TransactionManager.Domain.Entities;
using FirstAlly.TransactionManager.Infrastructure.Identity;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options), IApplicationDbContext
{
    public DbSet<ApiRequestLog> ApiRequestLogs => this.Set<ApiRequestLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
    }
}
