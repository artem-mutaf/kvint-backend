using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        // Primary Key
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .ValueGeneratedOnAdd();

        // Basic info
        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(300);

        builder.Property(p => p.Slug)
               .HasMaxLength(300)
               .IsRequired(false);

        builder.Property(p => p.Description)
               .IsRequired()
               .HasMaxLength(4000);

        builder.Property(p => p.ShortDescription)
               .HasMaxLength(800);

        // Alcohol-specific fields
        builder.Property(p => p.Type)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.GrapeVariety)
               .HasMaxLength(150);

        builder.Property(p => p.Year);

        builder.Property(p => p.AlcoholPercentage)
               .HasColumnType("decimal(5,2)");

        builder.Property(p => p.Volume)
               .HasMaxLength(20);

        builder.Property(p => p.Aging)
               .HasMaxLength(100);

        builder.Property(p => p.Award)
               .HasMaxLength(200);

        builder.Property(p => p.KvintSeries)
               .HasMaxLength(100);

        // Pricing & Stock
        builder.Property(p => p.Price)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.OldPrice)
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.StockQuantity)
               .IsRequired()
               .HasDefaultValue(0);

        builder.Property(p => p.IsInStock)
               .IsRequired()
               .HasDefaultValue(true);

        // Category
        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.CategoryId)
               .IsRequired();

        // Visual
        builder.Property(p => p.MainImageUrl)
               .HasMaxLength(500);

        // Status flags
        builder.Property(p => p.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(p => p.IsNew)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(p => p.IsRecommended)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(p => p.DisplayOrder)
               .IsRequired()
               .HasDefaultValue(0);

        // Rating
        builder.Property(p => p.AverageRating)
               .IsRequired()
               .HasDefaultValue(0.0)
               .HasColumnType("float");

        builder.Property(p => p.ReviewsCount)
               .IsRequired()
               .HasDefaultValue(0);

        // Dates
        builder.Property(p => p.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.UpdatedAt);

        // ==================== INDEXES ====================

        builder.HasIndex(p => p.Slug)
               .IsUnique();                          // Очень важно для SEO

        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => p.IsNew);
        builder.HasIndex(p => p.IsRecommended);
        builder.HasIndex(p => p.DisplayOrder);
        builder.HasIndex(p => p.Price);
        builder.HasIndex(p => p.StockQuantity);

        // Композитные индексы (самые полезные)
        builder.HasIndex(p => new { p.IsActive, p.CategoryId });
        builder.HasIndex(p => new { p.IsActive, p.IsRecommended, p.DisplayOrder });
        builder.HasIndex(p => new { p.IsActive, p.Price });
        builder.HasIndex(p => new { p.CategoryId, p.IsActive, p.DisplayOrder });

        // Для поиска новинок и рекомендаций
        builder.HasIndex(p => new { p.IsNew, p.IsActive });

        // Global Query Filter
        builder.HasQueryFilter(p => p.IsActive);
    }
}