using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class StoreLocationConfiguration : IEntityTypeConfiguration<StoreLocation>
{
    public void Configure(EntityTypeBuilder<StoreLocation> builder)
    {
        builder.ToTable("StoreLocations");

        // Primary Key
        builder.HasKey(sl => sl.Id);
        builder.Property(sl => sl.Id)
               .ValueGeneratedOnAdd();

        // Main info
        builder.Property(sl => sl.Name)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(sl => sl.Description)
               .HasMaxLength(1000);

        // Address
        builder.Property(sl => sl.Address)
               .IsRequired()
               .HasMaxLength(300);

        builder.Property(sl => sl.City)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(sl => sl.Country)
               .IsRequired()
               .HasMaxLength(100)
               .HasDefaultValue("Moldova");

        // Contact info
        builder.Property(sl => sl.PhoneNumber)
               .HasMaxLength(30);

        builder.Property(sl => sl.Email)
               .HasMaxLength(100);

        builder.Property(sl => sl.WorkingHours)
               .HasMaxLength(200);

        // Coordinates
        builder.Property(sl => sl.Latitude)
               .IsRequired()
               .HasColumnType("decimal(10,8)");

        builder.Property(sl => sl.Longitude)
               .IsRequired()
               .HasColumnType("decimal(11,8)");

        // Additional
        builder.Property(sl => sl.ImageUrl)
               .HasMaxLength(500);

        builder.Property(sl => sl.HasParking)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(sl => sl.HasWheelchairAccess)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(sl => sl.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(sl => sl.DisplayOrder)
               .IsRequired()
               .HasDefaultValue(0);

        // ==================== INDEXES ====================

        builder.HasIndex(sl => sl.City);
        builder.HasIndex(sl => sl.IsActive);
        builder.HasIndex(sl => sl.DisplayOrder);

        // Основные композитные индексы
        builder.HasIndex(sl => new { sl.IsActive, sl.DisplayOrder });
        builder.HasIndex(sl => new { sl.IsActive, sl.City, sl.DisplayOrder });

        // Для поиска ближайших магазинов
        builder.HasIndex(sl => new { sl.Latitude, sl.Longitude });

        // Global Query Filter — по умолчанию только активные магазины
        builder.HasQueryFilter(sl => sl.IsActive);
    }
}