using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        // Primary Key
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id)
               .ValueGeneratedOnAdd();

        // Relationship with Customer
        builder.HasOne(n => n.Customer)
               .WithMany(c => c.Notifications)
               .HasForeignKey(n => n.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(n => n.CustomerId)
               .IsRequired();

        // Main content
        builder.Property(n => n.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(n => n.Message)
               .IsRequired()
               .HasMaxLength(500);

        builder.Property(n => n.Body)
               .HasMaxLength(2000);

        // Notification Type (Enum)
        builder.Property(n => n.Type)
               .IsRequired()
               .HasConversion<string>();

        // Related entity (для глубоких ссылок)
        builder.Property(n => n.Link)
               .HasMaxLength(300);

        builder.Property(n => n.RelatedEntityType)
               .HasMaxLength(50);

        builder.Property(n => n.RelatedEntityId);

        // Status
        builder.Property(n => n.IsRead)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(n => n.ReadAt);

        // Dates
        builder.Property(n => n.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Campaign (для массовых уведомлений)
        builder.Property(n => n.CampaignId);

        // ==================== INDEXES ====================

        builder.HasIndex(n => n.CustomerId);
        builder.HasIndex(n => n.IsRead);
        builder.HasIndex(n => n.Type);
        builder.HasIndex(n => n.CreatedAt);
        builder.HasIndex(n => n.CampaignId);

        // Самый важный индекс — для подсчёта непрочитанных уведомлений
        builder.HasIndex(n => new { n.CustomerId, n.IsRead });

        // Композитные индексы для типичных запросов
        builder.HasIndex(n => new { n.CustomerId, n.IsRead, n.CreatedAt })
               .IsDescending(false, false, true); // сортировка по дате создания DESC

        builder.HasIndex(n => new { n.CustomerId, n.Type, n.IsRead });

        // Global Query Filter (опционально)
        // builder.HasQueryFilter(n => n.Customer.IsActive);
    }
}