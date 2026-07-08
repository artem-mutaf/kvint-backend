using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        // Primary Key
        builder.HasKey(oi => oi.Id);
        builder.Property(oi => oi.Id)
               .ValueGeneratedOnAdd();

        // Relationship with Order
        builder.HasOne(oi => oi.Order)
               .WithMany(o => o.Items)
               .HasForeignKey(oi => oi.OrderId)
               .OnDelete(DeleteBehavior.Cascade); // При удалении заказа удаляем все позиции

        builder.Property(oi => oi.OrderId)
               .IsRequired();

        // Relationship with Product
        builder.HasOne(oi => oi.Product)
               .WithMany()                        // Обычно не ведём обратную коллекцию в Product
               .HasForeignKey(oi => oi.ProductId)
               .OnDelete(DeleteBehavior.Restrict); // Защищаем товар от удаления, если есть в истории заказов

        builder.Property(oi => oi.ProductId)
               .IsRequired();

        // Snapshot data (данные на момент покупки)
        builder.Property(oi => oi.ProductName)
               .IsRequired()
               .HasMaxLength(300);

        builder.Property(oi => oi.ProductImage)
               .HasMaxLength(500);

        // Prices
        builder.Property(oi => oi.UnitPrice)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(oi => oi.Quantity)
               .IsRequired();

        builder.Property(oi => oi.TotalPrice)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // ==================== INDEXES ====================

        builder.HasIndex(oi => oi.OrderId);
        builder.HasIndex(oi => oi.ProductId);

        // Важный композитный индекс
        builder.HasIndex(oi => new { oi.OrderId, oi.ProductId });

        // Для аналитики по продажам товаров
        builder.HasIndex(oi => new { oi.ProductId, oi.OrderId });

        // Ограничения
        builder.Property(oi => oi.Quantity)
               .HasDefaultValue(1)
               .HasAnnotation("CheckConstraint:QuantityGreaterThanZero", "Quantity > 0");

        // Можно добавить проверку, что TotalPrice = UnitPrice * Quantity (на уровне БД)
        // builder.HasCheckConstraint("CK_OrderItem_TotalPrice", "TotalPrice = UnitPrice * Quantity");
    }
}