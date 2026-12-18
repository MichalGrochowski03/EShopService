using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Exceptions;
using EShopService.Sales.Domain.Identifiers;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class OrderStateTests
{
    private static Order CreateSubmittedOrder()
    {
        var order = new Order(Guid.NewGuid());

        order.AddProduct(
            Guid.NewGuid(),
            "Gaming Mouse",
            100m,
            2);

        order.SelectDelivery(
            new DeliveryOption(
                DeliveryMethod.Courier,
                new Money(20m)));

        order.PlaceOrder();

        return order;
    }

    private static Order CreateApprovedOrder()
    {
        var order = CreateSubmittedOrder();

        var reservation = order.Items.ToDictionary(
            item => item.ProductId,
            item => item.Quantity);

        order.ApproveOrder(order.Id, reservation);

        return order;
    }

    [Fact]
    public void PlaceOrder_StoresFinalAmount()
    {
        var order = CreateSubmittedOrder();

        Assert.Equal(OrderStatus.Submitted, order.Status);
        Assert.Equal(220m, order.SubmittedTotalAmount);
        Assert.Equal(220m, order.TotalAmount);
    }

    [Fact]
    public void ApproveOrder_WithFullReservation_ChangesStatus()
    {
        var order = CreateSubmittedOrder();

        var reservation = order.Items.ToDictionary(
            item => item.ProductId,
            item => item.Quantity);

        order.ApproveOrder(order.Id, reservation);

        Assert.Equal(OrderStatus.Approved, order.Status);
    }

    [Fact]
    public void ApproveOrder_WithEmptyReservation_ThrowsException()
    {
        var order = CreateSubmittedOrder();

        var reservation =
            new Dictionary<ProductId, Quantity>();

        Assert.Throws<InvalidOperationException>(
            () => order.ApproveOrder(
                order.Id, reservation));

        Assert.Equal(OrderStatus.Submitted, order.Status);
    }

    [Fact]
    public void RejectOrder_WithConfirmedRejection_ChangesStatus()
    {
        var order = CreateSubmittedOrder();

        order.RejectOrder(order.Id, true);

        Assert.Equal(OrderStatus.Rejected, order.Status);
    }

    [Fact]
    public void MarkOrderAsPaid_WithCorrectAmount_ChangesStatus()
    {
        var order = CreateApprovedOrder();

        order.MarkOrderAsPaid(
            order.Id,
            new PaymentId(Guid.NewGuid()),
            new Money(220m),
            true);

        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void MarkOrderAsPaid_WithWrongAmount_ThrowsException()
    {
        var order = CreateApprovedOrder();

        Assert.Throws<InvalidOperationException>(
            () => order.MarkOrderAsPaid(
                order.Id,
                new PaymentId(Guid.NewGuid()),
                new Money(200m),
                true));

        Assert.Equal(OrderStatus.Approved, order.Status);
    }

    [Fact]
    public void CancelOrder_WithRejectedPayment_ChangesStatus()
    {
        var order = CreateApprovedOrder();

        order.CancelOrder(
            order.Id,
            new PaymentId(Guid.NewGuid()),
            true);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void CancelOrder_WhenPaid_ThrowsException()
    {
        var order = CreateApprovedOrder();

        order.MarkOrderAsPaid(
            order.Id,
            new PaymentId(Guid.NewGuid()),
            new Money(220m),
            true);

        Assert.Throws<InvalidOrderStatusException>(
            () => order.CancelOrder(
                order.Id,
                new PaymentId(Guid.NewGuid()),
                true));

        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void MarkOrderAsPaid_WhenSubmitted_ThrowsException()
    {
        var order = CreateSubmittedOrder();

        Assert.Throws<InvalidOrderStatusException>(
            () => order.MarkOrderAsPaid(
                order.Id,
                new PaymentId(Guid.NewGuid()),
                new Money(220m),
                true));
    }

    [Fact]
    public void MarkOrderAsPaid_WhenAlreadyPaid_ThrowsException()
    {
        var order = CreateApprovedOrder();

        var paymentId = new PaymentId(Guid.NewGuid());

        order.MarkOrderAsPaid(
            order.Id,
            paymentId,
            new Money(220m),
            true);

        Assert.Throws<InvalidOrderStatusException>(
            () => order.MarkOrderAsPaid(
                order.Id,
                paymentId,
                new Money(220m),
                true));
    }
}