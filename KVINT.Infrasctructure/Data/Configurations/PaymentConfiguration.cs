using KVINT.Core.Entities;
using KVINT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        // Primary Key
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .ValueGeneratedOnAdd();

        // Relationship with Order
        builder.HasOne(p => p.Order)
               .WithMany(o => o.Payments)           // Добавь в Order: public virtual ICollection<Payment> Payments { get; set; }
               .HasForeignKey(p => p.OrderId)
               .OnDelete(DeleteBehavior.Cascade);   // При удалении заказа удаляем платежи

        builder.Property(p => p.OrderId)
               .IsRequired();

        // Payment Method
        builder.HasOne(p => p.PaymentMethod)
               .WithMany()                          // Обычно не ведём обратную коллекцию
               .HasForeignKey(p => p.PaymentMethodId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.PaymentMethodId)
               .IsRequired();

        // Financial
        builder.Property(p => p.Amount)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // Status (Enum)
        builder.Property(p => p.Status)
               .IsRequired()
               .HasDefaultValue(PaymentStatus.Pending)
               .HasConversion<string>();

        // Transaction info
        builder.Property(p => p.TransactionId)
               .HasMaxLength(100);

        builder.Property(p => p.PaymentDetails)
               .HasMaxLength(4000)                    // JSON или дополнительные данные
               .HasColumnType("nvarchar(max)");

        // Dates
        builder.Property(p => p.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.CompletedAt);

        // ==================== INDEXES ====================

        builder.HasIndex(p => p.OrderId);
        builder.HasIndex(p => p.PaymentMethodId);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.CreatedAt);
        builder.HasIndex(p => p.TransactionId)
               .IsUnique(false);                       // может быть null

        // Важные композитные индексы
        builder.HasIndex(p => new { p.OrderId, p.Status });
        builder.HasIndex(p => new { p.OrderId, p.CreatedAt });
        builder.HasIndex(p => new { p.Status, p.CreatedAt }); // для отчётов по платежам

        // Для поиска по внешнему ID транзакции
        builder.HasIndex(p => p.TransactionId);
    }
}