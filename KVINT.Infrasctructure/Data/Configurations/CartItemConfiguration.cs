using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");

        // Primary Key
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.Id)
            .ValueGeneratedOnAdd();

        // Relationships
        builder.HasOne(ci => ci.Cart)
            .WithMany(c => c.Items)           // Важно: связываем обратно с коллекцией в Cart
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade); // При удалении корзины удаляем все items

        builder.HasOne(ci => ci.Product)
            .WithMany()                       // Если в Product нет коллекции CartItems — оставляем так
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.Restrict); // Не удаляем продукт, если он есть в корзинах

        // Required properties
        builder.Property(ci => ci.CartId)
            .IsRequired();

        builder.Property(ci => ci.ProductId)
            .IsRequired();

        builder.Property(ci => ci.Quantity)
            .IsRequired();

        builder.Property(ci => ci.UnitPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");   // Рекомендуемая точность для денег

        builder.Property(ci => ci.AddedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(ci => ci.CartId);
        builder.HasIndex(ci => ci.ProductId);

        // Уникальность по (корзина + продукт + вариант) — одинаковый вариант дважды не добавить
        builder.HasIndex(ci => new { ci.CartId, ci.ProductId, ci.VariantId })
            .IsUnique();

        // Ограничения
        builder.Property(ci => ci.Quantity)
            .HasDefaultValue(1)
            .HasAnnotation("CheckConstraint:QuantityGreaterThanZero", "Quantity > 0");
    }
}