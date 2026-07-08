using KVINT.Infrasctructure.Repositories;
using KVINT.Services.Auth;
using KVINT.Services.Auth.Repositories;

namespace KVINT.Infrasctructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    // Репозитории
    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }
    public IProductImageRepository ProductImages { get; }
    public ICartRepository Carts { get; }
    public ICartItemRepository CartItems { get; }
    public IOrderRepository Orders { get; }
    public IOrderItemRepository OrderItems { get; }
    public ICustomerAddressRepository CustomerAddresses { get; }
    public IFavoriteRepository Favorites { get; }
    public IPaymentRepository Payments { get; }
    public IPaymentMethodRepository PaymentMethods { get; }
    public IProductReviewRepository ProductReviews { get; }
    public IStoreLocationRepository StoreLocations { get; }
    public ISupportTicketRepository SupportTickets { get; }
    public ISupportMessageRepository SupportMessages { get; }
    public INotificationRepository Notifications { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;

        Categories = new CategoryRepository(_context);
        Products = new ProductRepository(_context);
        ProductImages = new ProductImageRepository(_context);
        Carts = new CartRepository(_context);
        CartItems = new CartItemRepository(_context);
        Orders = new OrderRepository(_context);
        OrderItems = new OrderItemRepository(_context);
        CustomerAddresses = new CustomerAddressRepository(_context);
        Favorites = new FavoriteRepository(_context);
        Payments = new PaymentRepository(_context);
        PaymentMethods = new PaymentMethodRepository(_context);
        ProductReviews = new ProductReviewRepository(_context);
        StoreLocations = new StoreLocationRepository(_context);
        SupportTickets = new SupportTicketRepository(_context);
        SupportMessages = new SupportMessageRepository(_context);
        Notifications = new NotificationRepository(_context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        await _context.Database.CommitTransactionAsync();
    }

    public async Task RollbackAsync()
    {
        await _context.Database.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}