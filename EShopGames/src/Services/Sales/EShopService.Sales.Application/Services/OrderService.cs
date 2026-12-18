using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Application.DTOs;
using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Exceptions;

namespace EShopService.Sales.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> CreateOrderAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var order = new Order(customerId);

        await _orderRepository.SaveAsync(
            order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(
            orderId, cancellationToken);

        return order is null
            ? null
            : MapToDto(order);
    }

    public async Task<OrderDto> AddProductAsync(
        Guid orderId,
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId, cancellationToken);

        order.AddProduct(
            productId,
            productName,
            unitPrice,
            quantity);

        await _orderRepository.SaveAsync(
            order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto> SelectDeliveryMethodAsync(
        Guid orderId,
        string deliveryMethod,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId, cancellationToken);

        var delivery = DeliveryOptionFactory.Create(deliveryMethod);

        order.SelectDelivery(delivery);

        await _orderRepository.SaveAsync(
            order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto> PlaceOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId, cancellationToken);

        order.PlaceOrder();

        await _orderRepository.SaveAsync(
            order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(
    CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository
            .GetAllAsync(cancellationToken);

        return orders.Select(MapToDto).ToList();
    }

    public async Task DeleteOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId,
            cancellationToken);

        order.EnsureCanBeDeleted();

        await _orderRepository.DeleteAsync(
            order,
            cancellationToken);
    }

    private async Task<Order> GetExistingOrderOrThrowAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(
            orderId, cancellationToken);

        return order ?? throw new OrderNotFoundException(orderId);
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto(
            order.Id.Value,
            order.CustomerId.Value,
            order.Items
                .Select(item => new OrderItemDto(
                    item.ProductId.Value,
                    item.ProductName,
                    item.UnitPrice.Amount,
                    item.Quantity.Value,
                    item.LineTotal))
                .ToList(),
            order.DeliveryMethod,
            order.Status.ToString(),
            order.TotalAmount);
    }
}