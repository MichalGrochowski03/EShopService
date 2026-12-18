using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Application.DTOs;

namespace EShopService.Sales.Application.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<OrderDto?> GetOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<OrderDto> AddProductAsync(
        Guid orderId,
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity,
        CancellationToken cancellationToken = default);

    Task<OrderDto> SelectDeliveryMethodAsync(
        Guid orderId,
        string deliveryMethod,
        CancellationToken cancellationToken = default);

    Task<OrderDto> PlaceOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(
    CancellationToken cancellationToken = default);

    Task DeleteOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}