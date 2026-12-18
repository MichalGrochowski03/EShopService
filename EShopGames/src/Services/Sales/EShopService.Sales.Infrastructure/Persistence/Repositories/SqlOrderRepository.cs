using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using EShopService.Sales.Domain.Identifiers;

namespace EShopService.Sales.Infrastructure.Persistence.Repositories;

internal sealed class SqlOrderRepository : IOrderRepository
{
    private readonly SalesDbContext _dbContext;

    public SqlOrderRepository(SalesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Order?> GetByIdAsync(
    Guid orderId,
    CancellationToken cancellationToken = default)
    {
        if (orderId == Guid.Empty)
            return null;

        var typedOrderId = new OrderId(orderId);

        return await _dbContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.Id == typedOrderId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(order).State == EntityState.Detached)
        {
            await _dbContext.Orders.AddAsync(
                order,
                cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Orders.Remove(order);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}