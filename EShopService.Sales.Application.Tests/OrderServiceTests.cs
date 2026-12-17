using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Application.Services;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Exceptions;
using Moq;
using Xunit;

namespace EShopService.Sales.Application.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock = new();

    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _repositoryMock
            .Setup(r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _sut = new OrderService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidCustomerId_CreatesAndSavesOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        // Act
        var result = await _sut.CreateOrderAsync(customerId);

        // Assert
        Assert.NotEqual(Guid.Empty, result.OrderId);
        Assert.Equal(customerId, result.CustomerId);
        Assert.Equal("Draft", result.Status);
        Assert.Empty(result.Items);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.Is<Order>(o =>
                    o.CustomerId == customerId &&
                    o.Id == result.OrderId),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task AddProductAsync_WhenOrderExists_UpdatesAndSavesOrder()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act
        var result = await _sut.AddProductAsync(
            order.Id,
            Guid.NewGuid(),
            "Keyboard",
            150m,
            2);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(300m, result.TotalAmount);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()),
            Times.Once());

        _repositoryMock.Verify(
            r => r.SaveAsync(
                order,
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenOrderDoesNotExist_ThrowsAndNeverSaves()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                orderId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        // Act
        var exception =
            await Assert.ThrowsAsync<OrderNotFoundException>(() =>
                _sut.PlaceOrderAsync(orderId));

        // Assert
        Assert.Equal(orderId, exception.OrderId);
        Assert.Equal("order.not_found", exception.Code);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenOrderIsEmpty_ThrowsAndNeverSaves()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        order.SelectDeliveryMethod("Courier");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act
        await Assert.ThrowsAsync<EmptyOrderException>(() =>
            _sut.PlaceOrderAsync(order.Id));

        // Assert
        Assert.Equal(OrderStatus.Draft, order.Status);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task GetOrderAsync_WhenOrderExists_ReturnsOrderDto()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act
        var result = await _sut.GetOrderAsync(order.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result!.OrderId);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task SelectDeliveryMethodAsync_WhenOrderExists_SetsDeliveryAndSaves()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act
        var result = await _sut.SelectDeliveryMethodAsync(
            order.Id, "Courier");

        // Assert
        Assert.Equal("Courier", result.DeliveryMethod);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                order,
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task PlaceOrderAsync_WithValidOrder_PlacesAndSavesOrder()
    {
        // Arrange
        var order = new Order(Guid.NewGuid());

        order.AddProduct(Guid.NewGuid(), "Mouse", 100m, 2);
        order.SelectDeliveryMethod("Courier");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act
        var result = await _sut.PlaceOrderAsync(order.Id);

        // Assert
        Assert.Equal("Placed", result.Status);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                order,
                It.IsAny<CancellationToken>()),
            Times.Once());
    }
}