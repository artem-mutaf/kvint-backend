using KVINT.Core.Entities;
using KVINT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.ToTable("SupportTickets");

        // Primary Key
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .ValueGeneratedOnAdd();

        // Ticket Number (уникальный)
        builder.Property(t => t.TicketNumber)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(t => t.TicketNumber)
               .IsUnique();

        // Customer
        builder.HasOne(t => t.Customer)
               .WithMany(c => c.SupportTickets)
               .HasForeignKey(t => t.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.CustomerId)
               .IsRequired();

        // Main content
        builder.Property(t => t.Subject)
               .IsRequired()
               .HasMaxLength(300);

        builder.Property(t => t.Message)
               .IsRequired()
               .HasMaxLength(4000);

        // Assigned Admin (может быть null)
        builder.Property(t => t.AssignedToAdminId);

        // Enums
        builder.Property(t => t.Status)
               .IsRequired()
               .HasDefaultValue(TicketStatus.Open)
               .HasConversion<string>();

        builder.Property(t => t.Priority)
               .IsRequired()
               .HasDefaultValue(TicketPriority.Medium)
               .HasConversion<string>();

        builder.Property(t => t.Category)
               .IsRequired()
               .HasConversion<string>();

        // Dates
        builder.Property(t => t.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(t => t.UpdatedAt);
        builder.Property(t => t.ClosedAt);

        // Satisfaction
        builder.Property(t => t.SatisfactionRating)
               .HasAnnotation("CheckConstraint:RatingRange", "SatisfactionRating BETWEEN 1 AND 5");

        builder.Property(t => t.SatisfactionComment)
               .HasMaxLength(1000);

        // ==================== INDEXES ====================

        builder.HasIndex(t => t.CustomerId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.Priority);
        builder.HasIndex(t => t.Category);
        builder.HasIndex(t => t.CreatedAt);
        builder.HasIndex(t => t.AssignedToAdminId);

        // Важные композитные индексы
        builder.HasIndex(t => new { t.CustomerId, t.Status });
        builder.HasIndex(t => new { t.Status, t.Priority });
        builder.HasIndex(t => new { t.AssignedToAdminId, t.Status });
        builder.HasIndex(t => new { t.CustomerId, t.CreatedAt });

        // Для активных тикетов (очень частый запрос)
        builder.HasIndex(t => new { t.Status, t.CreatedAt });

        // Global Query Filter (опционально)
        // builder.HasQueryFilter(t => t.Status != TicketStatus.Closed);
    }
}