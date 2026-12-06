using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Infrastructure.Persistence;
using SweetShop.Infrastructure.Repositories;

namespace SweetShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<SweetShopDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IProductRepo, ProductRepo>();
        services.AddScoped<ICategoryRepo, CategoryRepo>();
        services.AddScoped<IUserRepo, UserRepo>();
        services.AddScoped<IOrderRepo, OrderRepo>();
        services.AddScoped<ITicketRepo, TicketRepo>();
        services.AddScoped<IAuthRepo, AuthRepo>();

        return services;
    }
}
