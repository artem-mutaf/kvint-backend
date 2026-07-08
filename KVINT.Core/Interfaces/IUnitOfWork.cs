using KVINT.Services.Auth.Repositories;

namespace KVINT.Services.Auth;

public interface IUnitOfWork
{
    // Репозитории
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IProductImageRepository ProductImages { get; }
    ICartRepository Carts { get; }
    ICartItemRepository CartItems { get; }
    IOrderRepository Orders { get; }
    IOrderItemRepository OrderItems { get; }
    ICustomerAddressRepository CustomerAddresses { get; }
    IFavoriteRepository Favorites { get; }
    IPaymentRepository Payments { get; }
    IPaymentMethodRepository PaymentMethods { get; }
    IProductReviewRepository ProductReviews { get; }
    IStoreLocationRepository StoreLocations { get; }
    ISupportTicketRepository SupportTickets { get; }
    ISupportMessageRepository SupportMessages { get; }
    INotificationRepository Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}