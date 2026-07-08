using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");

        // Primary Key
        builder.HasKey(pi => pi.Id);
        builder.Property(pi => pi.Id)
            .ValueGeneratedOnAdd();

        // Relationship with Product
        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade); // При удалении продукта удаляем все его фото

        builder.Property(pi => pi.ProductId)
            .IsRequired();

        // Main fields
        builder.Property(pi => pi.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(pi => pi.AltText)
            .HasMaxLength(300);

        builder.Property(pi => pi.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(pi => pi.IsMain)
            .IsRequired()
            .HasDefaultValue(false);

        // File info
        builder.Property(pi => pi.FileSize);

        builder.Property(pi => pi.FileName)
            .HasMaxLength(300);

        // ==================== INDEXES ====================

        builder.HasIndex(pi => pi.ProductId);
        builder.HasIndex(pi => pi.IsMain);
        builder.HasIndex(pi => pi.DisplayOrder);

        // Композитные индексы
        builder.HasIndex(pi => new { pi.ProductId, pi.DisplayOrder });
        
        // Важно: только одно главное изображение на продукт
        builder.HasIndex(pi => new { pi.ProductId, pi.IsMain })
            .IsUnique()
            .HasFilter("[IsMain] = 1");           // Partial Unique Index (SQL Server)

        // Для быстрой загрузки всех изображений продукта в правильном порядке
        builder.HasIndex(pi => new { pi.ProductId, pi.DisplayOrder, pi.IsMain });
    }
}