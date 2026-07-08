using KVINT.Core.Entities;
using KVINT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");

        // Primary Key
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // Customer relationship
        builder.HasOne(c => c.Customer)
            .WithMany()                    // Если у Customer есть ICollection<Cart>, то укажи .WithMany(c => c.Carts)
            .HasForeignKey(c => c.CustomerId)
            .OnDelete(DeleteBehavior.Cascade); // или Restrict/SetNull — по твоей бизнес-логике

        builder.Property(c => c.CustomerId)
            .IsRequired();

        // Dates
        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()"); // или "CURRENT_TIMESTAMP" для PostgreSQL

        builder.Property(c => c.UpdatedAt)
            .IsRequired(false);

        // Status (Enum)
        builder.Property(c => c.Status)
            .IsRequired()
            .HasDefaultValue(CartStatus.Active)
            .HasConversion<string>(); // или .HasConversion<int>() — на твой выбор

        // Indexes
        builder.HasIndex(c => c.CustomerId);
        builder.HasIndex(c => c.Status);                    // часто фильтруют по статусу
        builder.HasIndex(c => c.CreatedAt);

        // Composite index (полезно для частых запросов)
        builder.HasIndex(c => new { c.CustomerId, c.Status });

        // Global query filter (опционально — показывать только активные корзины)
        // builder.HasQueryFilter(c => c.Status == CartStatus.Active);
    }
}