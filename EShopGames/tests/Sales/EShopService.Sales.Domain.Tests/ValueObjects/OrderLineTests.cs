using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Identifiers;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class OrderLineTests
{
    [Fact]
    public void Create_WhenValuesAreValid_CalculatesLineTotal()
    {
        // Arrange
        var productId = new ProductId(Guid.NewGuid());

        // Act
        var orderLine = new OrderLine(
            productId,
            new Quantity(2),
            new Money(50m));

        // Assert
        Assert.Equal(100m, orderLine.LineTotal.Amount);
    }

    [Fact]
    public void IncreaseQuantity_WhenQuantityIsValid_ReturnsNewLine()
    {
        // Arrange
        var orderLine = new OrderLine(
            new ProductId(Guid.NewGuid()),
            new Quantity(2),
            new Money(50m));

        // Act
        var result = orderLine.IncreaseQuantity(
            new Quantity(3));

        // Assert
        Assert.Equal(5, result.Quantity.Value);
        Assert.Equal(250m, result.LineTotal.Amount);
        Assert.Equal(2, orderLine.Quantity.Value);
    }

    [Fact]
    public void Create_WhenProductIdIsNull_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new OrderLine(
                null!,
                new Quantity(2),
                new Money(50m)));
    }

    [Fact]
    public void Create_WhenLineTotalOverflows_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<OverflowException>(
            () => new OrderLine(
                new ProductId(Guid.NewGuid()),
                new Quantity(2),
                new Money(decimal.MaxValue)));
    }
}