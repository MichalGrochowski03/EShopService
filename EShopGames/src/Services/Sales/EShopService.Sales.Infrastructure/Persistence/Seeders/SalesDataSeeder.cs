using EShopService.Sales.Application.Services;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Identifiers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Infrastructure.Persistence.Seeders;

internal sealed class SalesDataSeeder : ISalesDataSeeder
{
    private readonly SalesDbContext _dbContext;

    public SalesDataSeeder(SalesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        if (_dbContext.Database.IsSqlServer())
        {
            await _dbContext.Database
                .MigrateAsync(cancellationToken);
        }
        else
        {
            await _dbContext.Database
                .EnsureCreatedAsync(cancellationToken);
        }

        if (await _dbContext.Orders
            .AnyAsync(cancellationToken))
        {
            return;
        }

        var firstOrder = new Order(
            Guid.Parse("11111111-1111-1111-1111-111111111111"));

        firstOrder.AddProduct(
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "Gaming Mouse",
            100m,
            2);

        firstOrder.SelectDelivery(
            DeliveryOptionFactory.Create("Courier"));

        var secondOrder = new Order(
            Guid.Parse("33333333-3333-3333-3333-333333333333"));

        await _dbContext.Orders.AddRangeAsync(
            new[] { firstOrder, secondOrder },
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}