using KVINT.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KVINT.Infrasctructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        // Если хочешь отдельную таблицу вместо AspNetUsers
        builder.ToTable("Customers");           // Рекомендуется для чистоты

        // Primary Key уже настроен в IdentityUser
        builder.HasKey(c => c.Id);

        // Personal Info
        builder.Property(c => c.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.LastName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Patronymic)
               .HasMaxLength(100);

        builder.Property(c => c.BirthDate)
               .HasColumnType("date");           // только дата, без времени

        builder.Property(c => c.AvatarUrl)
               .HasMaxLength(500);

        // System fields
        builder.Property(c => c.RegistrationDate)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(c => c.LastLoginDate);

        builder.Property(c => c.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(c => c.IsSubscribedToNewsletter)
               .IsRequired()
               .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(c => c.IsActive);
        builder.HasIndex(c => c.RegistrationDate);
        builder.HasIndex(c => new { c.FirstName, c.LastName });
        
        // Удобный поиск по ФИО
        builder.HasIndex(c => c.LastName);

        // Global Query Filter — по умолчанию только активные пользователи
        builder.HasQueryFilter(c => c.IsActive);

        // ==================== RELATIONSHIPS ====================

        // Addresses (One-to-Many)
        builder.HasMany(c => c.Addresses)
               .WithOne(a => a.Customer)
               .HasForeignKey(a => a.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Orders
        builder.HasMany(c => c.Orders)
               .WithOne(o => o.Customer)
               .HasForeignKey(o => o.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

        // Carts
        builder.HasMany(c => c.Carts)
               .WithOne(c => c.Customer)
               .HasForeignKey(c => c.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Favorites
        builder.HasMany(c => c.Favorites)
               .WithOne(f => f.Customer)
               .HasForeignKey(f => f.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Reviews
        builder.HasMany(c => c.Reviews)
               .WithOne(r => r.Customer)
               .HasForeignKey(r => r.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Support Tickets
        builder.HasMany(c => c.SupportTickets)
               .WithOne(t => t.Customer)
               .HasForeignKey(t => t.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Notifications
        builder.HasMany(c => c.Notifications)
               .WithOne(n => n.Customer)
               .HasForeignKey(n => n.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Можно добавить shadow property для FullName
        builder.Property<string>("FullName")
               .HasComputedColumnSql("[FirstName] + ' ' + [LastName]");
    }
}