using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailPMV.Data;
using RetailPMV.Interfaces;
using RetailPMV.Repositories;
using RetailPMV.Services;

namespace RetailPMV.Extensions
{
    // Extension to register DI services
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRetailServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IVentaRepository, VentaRepository>();

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IVentaService, VentaService>();

            return services;
        }
    }
}