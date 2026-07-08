using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class SupportMessageConfiguration : IEntityTypeConfiguration<SupportMessage>
{
    public void Configure(EntityTypeBuilder<SupportMessage> builder)
    {
        builder.ToTable("SupportMessages");

        // Primary Key
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .ValueGeneratedOnAdd();

        // Relationship with Ticket
        builder.HasOne(m => m.Ticket)
               .WithMany(t => t.Messages)           // Добавь в SupportTicket: ICollection<SupportMessage> Messages
               .HasForeignKey(m => m.TicketId)
               .OnDelete(DeleteBehavior.Cascade);   // При удалении тикета удаляем все сообщения

        builder.Property(m => m.TicketId)
               .IsRequired();

        // Sender Info
        builder.Property(m => m.SenderId)
               .IsRequired();

        builder.Property(m => m.SenderRole)
               .IsRequired()
               .HasMaxLength(20);                   // "Customer", "Admin", "System"

        builder.Property(m => m.SenderName)
               .IsRequired()
               .HasMaxLength(150);

        // Content
        builder.Property(m => m.Message)
               .IsRequired()
               .HasMaxLength(4000);

        builder.Property(m => m.AttachmentUrl)
               .HasMaxLength(500);

        // Read status
        builder.Property(m => m.IsRead)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(m => m.ReadAt)
               .IsRequired(false);                  // Рекомендую сделать nullable

        // Dates
        builder.Property(m => m.SentAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // ==================== INDEXES ====================

        builder.HasIndex(m => m.TicketId);
        builder.HasIndex(m => m.SenderId);
        builder.HasIndex(m => m.SentAt);
        builder.HasIndex(m => m.IsRead);

        // Важные композитные индексы
        builder.HasIndex(m => new { m.TicketId, m.IsRead });
        builder.HasIndex(m => new { m.TicketId, m.SentAt });
        builder.HasIndex(m => new { m.TicketId, m.SenderRole, m.SentAt });

        // Для быстрого получения последних сообщений
        builder.HasIndex(m => new { m.TicketId, m.SentAt })
               .IsDescending(false, true);
    }
}