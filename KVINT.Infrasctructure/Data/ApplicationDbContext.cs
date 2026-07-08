using KVINT.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KVINT.Infrasctructure.Data;

public class ApplicationDbContext : IdentityDbContext<Customer, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    
    // DbSets
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ProductReview> ProductReviews { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<CustomerAddress> CustomerAddresses { get; set; }
    public DbSet<SupportTicket> SupportTickets { get; set; }
    public DbSet<SupportMessage> SupportMessages { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<StoreLocation> StoreLocations { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<FavoriteItem> FavoriteItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Применяем все конфигурации из сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        // 2. Глобальные настройки (только то, что действительно нужно)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Убираем префикс "AspNet" для Identity таблиц
            if (entityType.ClrType.Namespace?.Contains("Microsoft.AspNetCore.Identity") == true)
            {
                entityType.SetTableName(entityType.ClrType.Name);
            }
            
            foreach (var property in entityType.GetProperties())
            {
                var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (type.IsEnum)
                {
                    // Конвертируем enum в строку
                    var converterType = typeof(EnumToStringConverter<>).MakeGenericType(type);
                    var converter = (ValueConverter)Activator.CreateInstance(converterType);
                    property.SetValueConverter(converter);
                }
            }
        }
    }
}