using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class OrderDeliveryTests
{
    [Fact]
    public void TotalAmount_WithCourier_IncludesDeliveryFee()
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

        Assert.Equal(220m, order.TotalAmount);
        Assert.Equal(20m, order.DeliveryFee);
    }

    [Fact]
    public void TotalAmount_WithPickupPoint_IncludesDeliveryFee()
    {
        var order = new Order(Guid.NewGuid());

        order.AddProduct(
            Guid.NewGuid(),
            "Gaming Mouse",
            100m,
            2);

        order.SelectDelivery(
            new DeliveryOption(
                DeliveryMethod.PickupPoint,
                new Money(10m)));

        Assert.Equal(210m, order.TotalAmount);
        Assert.Equal(10m, order.DeliveryFee);
    }

    [Fact]
    public void SelectDelivery_WhenChanged_ReplacesPreviousFee()
    {
        var order = new Order(Guid.NewGuid());

        order.SelectDelivery(
            new DeliveryOption(
                DeliveryMethod.Courier,
                new Money(20m)));

        order.SelectDelivery(
            new DeliveryOption(
                DeliveryMethod.PickupPoint,
                new Money(10m)));

        Assert.Equal(10m, order.DeliveryFee);
        Assert.Equal("PickupPoint", order.DeliveryMethod);
    }

    [Fact]
    public void TotalAmount_WithoutDelivery_HasNoDeliveryFee()
    {
        var order = new Order(Guid.NewGuid());

        order.AddProduct(
            Guid.NewGuid(),
            "Keyboard",
            100m,
            2);

        Assert.Equal(200m, order.TotalAmount);
        Assert.Equal(0m, order.DeliveryFee);
    }
}