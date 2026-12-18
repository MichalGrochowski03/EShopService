using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Exceptions;
using Xunit;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Domain.Tests;

public class OrderTests
{
    [Fact]
    public void CreateOrder_WithValidCustomerId_CreatesDraftOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        // Act
        var order = new Order(customerId);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id.Value);
        Assert.Equal(customerId, order.CustomerId.Value);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void AddProduct_WithValidProduct_AddsItemAndCalculatesTotal()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());
        var productId = Guid.NewGuid();

        // Act
        order.AddProduct(productId, "Mouse", 100m, 2);

        // Assert
        var item = Assert.Single(order.Items);

        Assert.Equal(productId, item.ProductId.Value);
        Assert.Equal(2, item.Quantity.Value);
        Assert.Equal(200m, item.LineTotal);
        Assert.Equal(200m, order.TotalAmount);
    }

    [Fact]
    public void AddProduct_WhenProductAlreadyExists_MergesQuantity()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());
        var productId = Guid.NewGuid();

        order.AddProduct(productId, "Keyboard", 150m, 1);

        // Act
        order.AddProduct(productId, "Keyboard", 150m, 2);

        // Assert
        var item = Assert.Single(order.Items);

        Assert.Equal(3, item.Quantity.Value);
        Assert.Equal(450m, order.TotalAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(100)]
    public void AddProduct_WithInvalidQuantity_ThrowsInvalidQuantityException(
        int quantity)
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        // Act
        var exception = Assert.Throws<InvalidQuantityException>(() =>
            order.AddProduct(
                Guid.NewGuid(), "Mouse", 100m, quantity));

        // Assert
        Assert.Equal("order.invalid_quantity", exception.Code);
        Assert.Equal(quantity, exception.AttemptedQuantity);
        Assert.Empty(order.Items);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-20)]
    public void AddProduct_WithInvalidPrice_ThrowsInvalidPriceException(
        int price)
    {
        // Arrange
        var order = new Order(Guid.NewGuid());
        decimal invalidPrice = price;

        // Act
        var exception = Assert.Throws<InvalidPriceException>(() =>
            order.AddProduct(
                Guid.NewGuid(), "Mouse", invalidPrice, 1));

        // Assert
        Assert.Equal("order.invalid_price", exception.Code);
        Assert.Equal(invalidPrice, exception.AttemptedPrice);
        Assert.Empty(order.Items);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(99)]
    public void AddProduct_WithBoundaryQuantity_AddsItem(int quantity)
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        // Act
        order.AddProduct(Guid.NewGuid(), "Cable", 10m, quantity);

        // Assert
        var item = Assert.Single(order.Items);
        Assert.Equal(quantity, item.Quantity.Value);
    }

    [Fact]
    public void AddProduct_WhenCombinedQuantityExceedsLimit_ThrowsException()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());
        var productId = Guid.NewGuid();

        order.AddProduct(productId, "Mouse", 100m, 99);

        // Act
        var exception = Assert.Throws<InvalidQuantityException>(() =>
            order.AddProduct(productId, "Mouse", 100m, 1));

        // Assert
        Assert.Equal(100, exception.AttemptedQuantity);
        Assert.Equal(99, Assert.Single(order.Items).Quantity.Value);
    }

    [Fact]
    public void SelectDeliveryMethod_WithValidMethod_SetsDeliveryMethod()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        // Act
        order.SelectDelivery(
    new DeliveryOption(
        DeliveryMethod.Courier,
        new Money(20m)));

        // Assert
        Assert.Equal("Courier", order.DeliveryMethod);
    }

    [Fact]
    public void PlaceOrder_WhenOrderIsEmpty_ThrowsEmptyOrderException()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());
        order.SelectDelivery(
    new DeliveryOption(
        DeliveryMethod.Courier,
        new Money(20m)));

        // Act
        var exception = Assert.Throws<EmptyOrderException>(() =>
            order.PlaceOrder());

        // Assert
        Assert.Equal("order.empty", exception.Code);
        Assert.Equal(order.Id.Value, exception.OrderId);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void PlaceOrder_WithoutDeliveryMethod_ThrowsDeliveryMethodRequiredException()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        order.AddProduct(Guid.NewGuid(), "Mouse", 100m, 1);

        // Act
        var exception =
            Assert.Throws<DeliveryMethodRequiredException>(() =>
                order.PlaceOrder());

        // Assert
        Assert.Equal("order.delivery_method_required", exception.Code);
        Assert.Equal(order.Id.Value, exception.OrderId);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void PlaceOrder_WithItemsAndDelivery_ChangesStatusToPlaced()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        order.AddProduct(Guid.NewGuid(), "Mouse", 100m, 2);
        order.SelectDelivery(
    new DeliveryOption(
        DeliveryMethod.Courier,
        new Money(20m)));

        // Act
        order.PlaceOrder();

        // Assert
        Assert.Equal(OrderStatus.Submitted, order.Status);
        Assert.Equal(220m, order.TotalAmount);
    }

    [Fact]
    public void AddProduct_WhenOrderIsPlaced_ThrowsInvalidOrderStatusException()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        order.AddProduct(Guid.NewGuid(), "Mouse", 100m, 1);
        order.SelectDelivery(
    new DeliveryOption(
        DeliveryMethod.Courier,
        new Money(20m)));
        order.PlaceOrder();

        // Act
        var exception =
            Assert.Throws<InvalidOrderStatusException>(() =>
                order.AddProduct(
                    Guid.NewGuid(), "Keyboard", 150m, 1));

        // Assert
        Assert.Equal("order.invalid_status", exception.Code);
        Assert.Equal(OrderStatus.Submitted, exception.CurrentStatus);
        Assert.Equal("AddProduct", exception.AttemptedOperation);
        Assert.Single(order.Items);
    }
}