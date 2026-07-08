using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");

        // Primary Key
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .ValueGeneratedOnAdd();

        // Relationship with Customer
        builder.HasOne(f => f.Customer)
            .WithMany(c => c.Favorites)
            .HasForeignKey(f => f.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(f => f.CustomerId)
            .IsRequired();

        // Basic properties
        builder.Property(f => f.Name)
            .HasMaxLength(200)
            .IsRequired(false);                    // Можно оставить null для "Основное избранное"

        builder.Property(f => f.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(f => f.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // ==================== INDEXES ====================

        builder.HasIndex(f => f.CustomerId);
        builder.HasIndex(f => f.IsDefault);
        builder.HasIndex(f => f.CreatedAt);

        // Только один "Default" избранный список у пользователя
        builder.HasIndex(f => new { f.CustomerId, f.IsDefault })
            .IsUnique()
            .HasFilter("[IsDefault] = 1");           // Partial Unique Index (SQL Server)

        // Композитный индекс для частых запросов
        builder.HasIndex(f => new { f.CustomerId, f.IsDefault, f.CreatedAt });

        // Global Query Filter (опционально)
        // builder.HasQueryFilter(f => f.Customer.IsActive); // если нужно
    }
}