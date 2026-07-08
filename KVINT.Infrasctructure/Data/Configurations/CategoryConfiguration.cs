using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        // Primary Key
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // Required fields
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Slug)
            .HasMaxLength(200)
            .IsRequired(false); // можно сделать required позже

        builder.Property(c => c.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.ImageUrl)
            .HasMaxLength(500);

        // Hierarchy (Self-referencing)
        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict); // Важно! Не каскадное удаление в иерархии

        // Basic properties
        builder.Property(c => c.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Indexes
        builder.HasIndex(c => c.Slug)
            .IsUnique();                    // Slug должен быть уникальным

        builder.HasIndex(c => c.ParentCategoryId);
        builder.HasIndex(c => c.IsActive);
        builder.HasIndex(c => c.DisplayOrder);

        // Композитные индексы
        builder.HasIndex(c => new { c.ParentCategoryId, c.DisplayOrder });
        builder.HasIndex(c => new { c.ParentCategoryId, c.IsActive });

        // Global Query Filter — показывать только активные категории
        builder.HasQueryFilter(c => c.IsActive);

        // Если хочешь отключать фильтр в отдельных запросах:
        // .HasQueryFilter(null) или использовать IgnoreQueryFilters()
    }
}