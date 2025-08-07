namespace FirstAlly.TransactionManager.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FirstAlly.TransactionManager.Domain.Common;


public class BaseAuditableEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseAuditableEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(t => t.ApprovedBy)
            .HasColumnType("varchar(100)")
            .HasColumnName("APPROVED_BY");
        builder.Property(t => t.CreatedBy)
               .IsRequired()
               .HasColumnType("varchar(100)")
               .HasMaxLength(100)
               .HasColumnName("CREATED_BY");
        builder.Property(t => t.HashValue)
                .IsRequired()
                .HasColumnType("varchar(500)")
                .HasMaxLength(500)
                .HasColumnName("HASH_VALUE");
        builder.Property(t => t.LastModifiedBy)
            .IsRequired()
            .HasColumnType("varchar(100)")
            .HasColumnName("LAST_MODIFIED_BY")
            .HasMaxLength(100);
        builder.Property(t => t.Status)
            .IsRequired()
            .HasColumnType("varchar(50)")
            .HasColumnName("STATUS")
            .HasMaxLength(50);
        builder.Property(t => t.DeletedFlag)
            .IsRequired()
            .HasColumnType("varchar(50)")
            .HasColumnName("DELETED_FLAG")
            .HasMaxLength(50);
        builder.Property(t => t.RowVersion)
            .IsRequired()
            .HasColumnType("varchar(50)")
            .HasColumnName("ROW_VERSION");
        builder.Property(t => t.Status)
            .IsRequired()
            .HasColumnType("varchar(50)")
            .HasMaxLength(50)
            .HasColumnName("STATUS");
        builder.Property(t => t.DateApproved)
            .HasColumnType("date")
            .HasColumnName("DATE_APPROVED");
        builder.Property(t => t.DateCreated)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName("DATE_CREATED");
        builder.Property(t => t.LastModifiedDate)
            .HasColumnType("date")
            .HasColumnName("LAST_MODIFIED_DATE")
            .IsRequired(false);
        builder.Property(t => t.LastModifiedTime)
            .HasColumnName("LAST_MODIFED_TIME")
            .IsRequired(false);
        builder.Property(t => t.TimeApproved)
            .HasColumnName("TIME_APPROVED")
            .IsRequired(false);
        builder.Property(t => t.TimeCreated)
            .HasColumnName("TIME_CREATED")
            .IsRequired();
        builder.Property(t => t.DeletedBy)
            .HasColumnName("DELETED_BY")
            .IsRequired(false);
        builder.Property(t => t.DeletedTime)
            .HasColumnName("DELETED_TIME")
            .IsRequired();
    }
}
