using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Entities;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Exceptions;

namespace EShopService.Sales.Domain.Aggregates;

public sealed class Order
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set;}

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public string? DeliveryMethod { get; private set; }

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public decimal TotalAmount =>
        _items.Sum(item => item.LineTotal);

    private Order()
    {
    }
    public Order(Guid customerId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException(
                "CustomerId cannot be empty.",
                nameof(customerId));
        }

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Draft;
    }

    public void AddProduct(
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        EnsureDraft(nameof(AddProduct));

        OrderItem.ValidateProduct(
            productId,
            productName,
            unitPrice);

        var existingItem = _items.FirstOrDefault(
            item => item.ProductId == productId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
            return;
        }

        var newItem = new OrderItem(
            productId,
            productName,
            unitPrice,
            quantity);

        _items.Add(newItem);
    }

    public void SelectDeliveryMethod(string deliveryMethod)
    {
        EnsureDraft(nameof(SelectDeliveryMethod));

        if (string.IsNullOrWhiteSpace(deliveryMethod))
        {
            throw new ArgumentException(
                "Delivery method cannot be empty.",
                nameof(deliveryMethod));
        }

        DeliveryMethod = deliveryMethod.Trim();
    }

    public void PlaceOrder()
    {
        EnsureDraft(nameof(PlaceOrder));

        if (_items.Count == 0)
        {
            throw new EmptyOrderException(Id);
        }

        if (string.IsNullOrWhiteSpace(DeliveryMethod))
        {
            throw new DeliveryMethodRequiredException(Id);
        }

        Status = OrderStatus.Placed;
    }

    private void EnsureDraft(string operation)
    {
        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOrderStatusException(
                Status,
                operation);
        }
    }
    public void EnsureCanBeDeleted()
    {
        EnsureDraft("DeleteOrder");
    }
}