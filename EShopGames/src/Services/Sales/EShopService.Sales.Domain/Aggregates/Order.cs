using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Entities;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Exceptions;
using EShopService.Sales.Domain.Identifiers;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Domain.Aggregates;

public sealed class Order
{
    private readonly List<OrderItem> _items = new();

    public OrderId Id { get; private set; } = null!;

    public CustomerId CustomerId { get; private set; } = null!;

    public OrderStatus Status { get; private set; }

    public DeliveryOption? Delivery { get; private set; }

    public string? DeliveryMethod =>
        Delivery?.Method.ToString();

    public decimal DeliveryFee =>
        Delivery?.Fee.Amount ?? 0m;

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public decimal? SubmittedTotalAmount { get; private set; }

    public decimal TotalAmount =>
        SubmittedTotalAmount ??
        (_items.Sum(item => item.LineTotal) + DeliveryFee);

    private Order()
    {
    }

    public Order(Guid customerId)
    {
        Id = OrderId.New();
        CustomerId = new CustomerId(customerId);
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
            item => item.ProductId.Value == productId);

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

    public void SelectDelivery(DeliveryOption delivery)
    {
        EnsureDraft(nameof(SelectDelivery));

        ArgumentNullException.ThrowIfNull(delivery);

        Delivery = delivery;
    }

    public void PlaceOrder()
    {
        EnsureDraft(nameof(PlaceOrder));

        if (_items.Count == 0)
        {
            throw new EmptyOrderException(Id.Value);
        }

        if (Delivery is null)
        {
            throw new DeliveryMethodRequiredException(Id.Value);
        }

        SubmittedTotalAmount = TotalAmount;

        Status = OrderStatus.Submitted;
    }
    public void ApproveOrder(
    OrderId reservationOrderId,
    IReadOnlyDictionary<ProductId, Quantity> reservedProducts)
    {
        EnsureStatus(
            OrderStatus.Submitted,
            nameof(ApproveOrder));

        ArgumentNullException.ThrowIfNull(reservedProducts);

        if (reservationOrderId != Id)
            throw new InvalidOperationException(
                "Reservation belongs to another order.");

        foreach (var item in _items)
        {
            if (!reservedProducts.TryGetValue(
                    item.ProductId, out var quantity) ||
                quantity is null ||
                quantity.Value != item.Quantity.Value)
            {
                throw new InvalidOperationException(
                    "Product reservation is incomplete.");
            }
        }

        Status = OrderStatus.Approved;
    }
    public void RejectOrder(
    OrderId reservationOrderId,
    bool reservationRejected)
    {
        EnsureStatus(
            OrderStatus.Submitted,
            nameof(RejectOrder));

        if (reservationOrderId != Id || !reservationRejected)
        {
            throw new InvalidOperationException(
                "Reservation rejection is not confirmed.");
        }

        Status = OrderStatus.Rejected;
    }
    public void MarkOrderAsPaid(
    OrderId paymentOrderId,
    PaymentId paymentId,
    Money paymentAmount,
    bool paymentAccepted)
    {
        EnsureStatus(
            OrderStatus.Approved,
            nameof(MarkOrderAsPaid));

        ArgumentNullException.ThrowIfNull(paymentId);
        ArgumentNullException.ThrowIfNull(paymentAmount);

        if (paymentOrderId != Id ||
            !paymentAccepted ||
            paymentAmount.Amount != SubmittedTotalAmount ||
            paymentAmount.Currency != "PLN")
        {
            throw new InvalidOperationException(
                "Payment does not match the order.");
        }

        Status = OrderStatus.Paid;
    }
    public void CancelOrder(
    OrderId paymentOrderId,
    PaymentId paymentId,
    bool paymentRejected)
    {
        EnsureStatus(
            OrderStatus.Approved,
            nameof(CancelOrder));

        ArgumentNullException.ThrowIfNull(paymentId);

        if (paymentOrderId != Id || !paymentRejected)
        {
            throw new InvalidOperationException(
                "Payment rejection is not confirmed.");
        }

        Status = OrderStatus.Cancelled;
    }

    public void EnsureCanBeDeleted()
    {
        EnsureDraft("DeleteOrder");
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
    private void EnsureStatus(
    OrderStatus expectedStatus,
    string operation)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOrderStatusException(
                Status,
                operation);
        }
    }
}