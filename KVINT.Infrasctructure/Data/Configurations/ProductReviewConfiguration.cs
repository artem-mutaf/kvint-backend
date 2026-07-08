using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.ToTable("ProductReviews");

        // Primary Key
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
               .ValueGeneratedOnAdd();

        // Relationships
        builder.HasOne(r => r.Product)
               .WithMany(p => p.Reviews)
               .HasForeignKey(r => r.ProductId)
               .OnDelete(DeleteBehavior.Cascade); // При удалении товара удаляем отзывы

        builder.HasOne(r => r.Customer)
               .WithMany(c => c.Reviews)
               .HasForeignKey(r => r.CustomerId)
               .OnDelete(DeleteBehavior.Restrict); // Защищаем историю отзывов

        builder.Property(r => r.ProductId)
               .IsRequired();

        builder.Property(r => r.CustomerId)
               .IsRequired();

        // Rating & Content
        builder.Property(r => r.Rating)
               .IsRequired();

        builder.Property(r => r.Title)
               .HasMaxLength(200);

        builder.Property(r => r.Comment)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(r => r.Pros)
               .HasMaxLength(500);

        builder.Property(r => r.Cons)
               .HasMaxLength(500);

        // Moderation
        builder.Property(r => r.IsVerified)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(r => r.IsApproved)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(r => r.ModeratorComment)
               .HasMaxLength(500);

        // Seller Response
        builder.Property(r => r.SellerResponse)
               .HasMaxLength(1000);

        builder.Property(r => r.SellerResponseDate);

        // Dates
        builder.Property(r => r.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(r => r.UpdatedAt);

        // ==================== INDEXES ====================

        builder.HasIndex(r => r.ProductId);
        builder.HasIndex(r => r.CustomerId);
        builder.HasIndex(r => r.Rating);
        builder.HasIndex(r => r.CreatedAt);
        builder.HasIndex(r => r.IsApproved);
        builder.HasIndex(r => r.IsVerified);

        // Самые важные композитные индексы
        builder.HasIndex(r => new { r.ProductId, r.IsApproved });
        builder.HasIndex(r => new { r.ProductId, r.IsApproved, r.CreatedAt });
        builder.HasIndex(r => new { r.CustomerId, r.IsApproved });

        // Для статистики и сортировки по рейтингу
        builder.HasIndex(r => new { r.ProductId, r.Rating, r.CreatedAt });

        // Global Query Filter — по умолчанию показываем только одобренные отзывы
        builder.HasQueryFilter(r => r.IsApproved);

        // Check Constraint для рейтинга (1-5)
        builder.HasCheckConstraint("CK_ProductReview_Rating", "Rating BETWEEN 1 AND 5");
    }
}