using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Infrastructure.Persistence;
using EShopService.Sales.Infrastructure.Persistence.Repositories;
using EShopService.Sales.Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EShopService.Sales.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["Persistence:Provider"];

        services.AddDbContext<SalesDbContext>(options =>
        {
            if (provider == "InMemory")
            {
                options.UseInMemoryDatabase(
                    "EShopServiceSales");
            }
            else if (provider == "SqlServer")
            {
                var connectionString = configuration
                    .GetConnectionString("SalesDatabase")
                    ?? throw new InvalidOperationException(
                        "Missing connection string.");

                options.UseSqlServer(connectionString);
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unsupported provider: {provider}");
            }
        });

        services.AddScoped<
            IOrderRepository,
            SqlOrderRepository>();

        services.AddScoped<
            ISalesDataSeeder,
            SalesDataSeeder>();

        return services;
    }
}