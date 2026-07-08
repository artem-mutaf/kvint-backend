using KVINT.Infrasctructure.Data;
using KVINT.Infrasctructure.Repositories;
using KVINT.Services.Auth;
using KVINT.Services.Auth.Repositories;
using KVINT.Services.Cart;
using KVINT.Services.Category;
using KVINT.Services.Addresses;
using KVINT.Services.Favorite;
using KVINT.Services.Notification;
using KVINT.Services.Order;
using KVINT.Services.Payment;
using KVINT.Services.PaymentMethod;
using KVINT.Services.Product;
using KVINT.Services.ProductReview;
using KVINT.Services.StoreLocation;
using KVINT.Services.Support;
using Microsoft.Extensions.DependencyInjection;

namespace KVINT.Services.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPaymentMethodService, PaymentMethodService>();
        services.AddScoped<ICustomerAddressService, CustomerAddressService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IProductReviewService, ProductReviewService>();
        services.AddScoped<IStoreLocationService, StoreLocationService>();
        services.AddScoped<ISupportTicketService, SupportTicketService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}