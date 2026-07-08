using KVINT.Core.Entities;
using KVINT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses");

        // Primary Key
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
               .ValueGeneratedOnAdd();

        // Relationship with Customer
        builder.HasOne(a => a.Customer)
               .WithMany(c => c.Addresses)
               .HasForeignKey(a => a.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(a => a.CustomerId)
               .IsRequired();

        // Address Type (Enum)
        builder.Property(a => a.Type)
               .IsRequired()
               .HasDefaultValue(AddressType.Shipping)
               .HasConversion<string>();        // или int — на выбор

        // Recipient Info
        builder.Property(a => a.RecipientName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(a => a.PhoneNumber)
               .IsRequired()
               .HasMaxLength(30);

        builder.Property(a => a.Email)
               .HasMaxLength(100);

        // Address fields
        builder.Property(a => a.Country)
               .IsRequired()
               .HasMaxLength(100)
               .HasDefaultValue("Moldova");

        builder.Property(a => a.City)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(a => a.Street)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(a => a.Building)
               .HasMaxLength(50);

        builder.Property(a => a.Apartment)
               .HasMaxLength(50);

        builder.Property(a => a.PostalCode)
               .HasMaxLength(20);

        builder.Property(a => a.Entrance)
               .HasMaxLength(10);

        builder.Property(a => a.Floor)
               .HasMaxLength(10);

        builder.Property(a => a.IntercomCode)
               .HasMaxLength(20);

        builder.Property(a => a.DeliveryInstructions)
               .HasMaxLength(500);

        // Coordinates
        builder.Property(a => a.Latitude)
               .HasColumnType("decimal(10,8)");

        builder.Property(a => a.Longitude)
               .HasColumnType("decimal(11,8)");

        // Status fields
        builder.Property(a => a.IsDefault)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(a => a.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        // Dates
        builder.Property(a => a.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(a => a.UpdatedAt)
               .IsRequired(false);

        // ==================== INDEXES ====================

        builder.HasIndex(a => a.CustomerId);
        builder.HasIndex(a => a.IsActive);
        builder.HasIndex(a => a.Type);
        builder.HasIndex(a => a.IsDefault);

        // Важно: только один адрес по умолчанию у пользователя
        builder.HasIndex(a => new { a.CustomerId, a.IsDefault })
               .IsUnique()
               .HasFilter("[IsDefault] = 1");     // Partial unique index (SQL Server)

        // Композитный индекс для частых запросов
        builder.HasIndex(a => new { a.CustomerId, a.IsActive, a.Type });

        // Global Query Filter
        builder.HasQueryFilter(a => a.IsActive);
    }
}