using Infrastructure.Context;
using Infrastructure.EFCores;
using Infrastructure.Implematations;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class ServiceCollectionExtenssions
    {
        public static void AddInfrastractureServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<IContext, AppDbContext>(options =>
            {
                options.UseSqlite(connectionString);
            });

            services.AddScoped<IContext>(provider => provider.GetRequiredService<AppDbContext>());
            services.AddScoped<IOrderService, OrderService>();
        }
    }
}
