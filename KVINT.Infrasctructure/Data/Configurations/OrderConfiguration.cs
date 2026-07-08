using KVINT.Core.Entities;
using KVINT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        // Primary Key
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
               .ValueGeneratedOnAdd();

        // Order Number — уникальный и человекочитаемый
        builder.Property(o => o.OrderNumber)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(o => o.OrderNumber)
               .IsUnique();

        // Customer
        builder.HasOne(o => o.Customer)
               .WithMany(c => c.Orders)
               .HasForeignKey(o => o.CustomerId)
               .OnDelete(DeleteBehavior.Restrict); // Заказы не должны удаляться при удалении клиента

        builder.Property(o => o.CustomerId)
               .IsRequired();

        // Dates
        builder.Property(o => o.OrderDate)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(o => o.PaidDate);
        builder.Property(o => o.ShippedDate);
        builder.Property(o => o.DeliveredDate);

        // Shipping Address (может быть null, если самовывоз)
        builder.HasOne(o => o.ShippingAddress)
               .WithMany()                          // Обычно не делаем обратную навигацию из адреса в заказы
               .HasForeignKey(o => o.CustomerAddressId)
               .OnDelete(DeleteBehavior.SetNull);   // При удалении адреса — обнуляем ссылку

        builder.Property(o => o.CustomerAddressId)
               .IsRequired(false);

        // Pickup Location (null если доставка)
        builder.HasOne(o => o.PickupLocation)
               .WithMany()
               .HasForeignKey(o => o.PickupLocationId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.Property(o => o.PickupLocationId)
               .IsRequired(false);

        // Payment Method
        builder.HasOne(o => o.PaymentMethod)
               .WithMany()
               .HasForeignKey(o => o.PaymentMethodId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.PaymentMethodId)
               .IsRequired();

        // Financials
        builder.Property(o => o.Subtotal)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(o => o.ShippingCost)
               .IsRequired()
               .HasColumnType("decimal(18,2)")
               .HasDefaultValue(0);

        builder.Property(o => o.DiscountAmount)
               .IsRequired()
               .HasColumnType("decimal(18,2)")
               .HasDefaultValue(0);

        builder.Property(o => o.TotalAmount)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // Statuses (Enums)
        builder.Property(o => o.OrderStatus)
               .IsRequired()
               .HasDefaultValue(OrderStatus.Pending)
               .HasConversion<string>();

        builder.Property(o => o.PaymentStatus)
               .IsRequired()
               .HasDefaultValue(PaymentStatus.Pending)
               .HasConversion<string>();

        // Additional info
        builder.Property(o => o.CustomerNotes)
               .HasMaxLength(1000);

        builder.Property(o => o.AdminNotes)
               .HasMaxLength(1000);

        builder.Property(o => o.TrackingNumber)
               .HasMaxLength(100);

        builder.Property(o => o.DeliveryCompany)
               .HasMaxLength(100);

        // ==================== INDEXES ====================

        builder.HasIndex(o => o.CustomerId);
        builder.HasIndex(o => o.OrderStatus);
        builder.HasIndex(o => o.PaymentStatus);
        builder.HasIndex(o => o.OrderDate);
        builder.HasIndex(o => o.CustomerAddressId);

        // Самые важные композитные индексы
        builder.HasIndex(o => new { o.CustomerId, o.OrderStatus });
        builder.HasIndex(o => new { o.CustomerId, o.OrderDate });
        builder.HasIndex(o => new { o.OrderStatus, o.PaymentStatus, o.OrderDate });

        // Для аналитики и отчётов
        builder.HasIndex(o => o.PaidDate);
        builder.HasIndex(o => o.DeliveredDate);

        // Global Query Filter (опционально)
        // builder.HasQueryFilter(o => o.Customer.IsActive);
    }
}