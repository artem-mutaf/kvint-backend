using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.ToTable("PaymentMethods");

        // Primary Key
        builder.HasKey(pm => pm.Id);
        builder.Property(pm => pm.Id)
            .ValueGeneratedOnAdd();

        // Main properties
        builder.Property(pm => pm.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pm => pm.Description)
            .HasMaxLength(500);

        builder.Property(pm => pm.LogoUrl)
            .HasMaxLength(500);

        builder.Property(pm => pm.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(pm => pm.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        // ==================== INDEXES ====================

        builder.HasIndex(pm => pm.Name)
            .IsUnique();

        builder.HasIndex(pm => pm.IsActive);
        builder.HasIndex(pm => pm.DisplayOrder);

        // Композитный индекс для сортировки активных методов
        builder.HasIndex(pm => new { pm.IsActive, pm.DisplayOrder });

        // Global Query Filter — по умолчанию только активные способы оплаты
        builder.HasQueryFilter(pm => pm.IsActive);
    }
}