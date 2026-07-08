using KVINT.Core.Entities;
using KVINT.Services.Auth;
using KVINT.Infrasctructure.Configuration;
using KVINT.Infrasctructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KVINT.Infrasctructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // ====================== DATABASE ======================
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly("KVINT.API");
                    sqlOptions.EnableRetryOnFailure(3);
                });
        });

        // ====================== IDENTITY ======================
        services.AddIdentityCore<Customer>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // ====================== JWT ======================
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        // Только то, что относится к Infrastructure
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}