using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class FavoriteItemConfiguration : IEntityTypeConfiguration<FavoriteItem>
{
    public void Configure(EntityTypeBuilder<FavoriteItem> builder)
    {
        builder.ToTable("FavoriteItems");

        // Primary Key
        builder.HasKey(fi => fi.Id);
        builder.Property(fi => fi.Id)
            .ValueGeneratedOnAdd();

        // Relationships
        builder.HasOne(fi => fi.Favorite)
            .WithMany(f => f.Items)
            .HasForeignKey(fi => fi.FavoriteId)
            .OnDelete(DeleteBehavior.Cascade);     // При удалении списка — удаляем все items

        builder.HasOne(fi => fi.Product)
            .WithMany()                            // Если в Product нет коллекции FavoriteItems
            .HasForeignKey(fi => fi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);    // Не удаляем продукт, если он в избранном

        // Required fields
        builder.Property(fi => fi.FavoriteId)
            .IsRequired();

        builder.Property(fi => fi.ProductId)
            .IsRequired();

        builder.Property(fi => fi.AddedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(fi => fi.Note)
            .HasMaxLength(500);

        // ==================== INDEXES ====================

        builder.HasIndex(fi => fi.FavoriteId);
        builder.HasIndex(fi => fi.ProductId);
        builder.HasIndex(fi => fi.AddedAt);

        // Самое важное: один и тот же товар может быть в списке только один раз
        builder.HasIndex(fi => new { fi.FavoriteId, fi.ProductId })
            .IsUnique();

        // Композитный индекс для типичных запросов
        builder.HasIndex(fi => new { fi.FavoriteId, fi.AddedAt });
    }
}