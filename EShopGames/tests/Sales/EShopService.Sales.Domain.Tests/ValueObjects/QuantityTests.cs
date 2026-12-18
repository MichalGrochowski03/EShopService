using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class QuantityTests
{
    [Fact]
    public void IncreaseBy_WhenQuantityIsValid_ReturnsSum()
    {
        // Arrange
        var quantity = new Quantity(2);

        // Act
        var result = quantity.IncreaseBy(
            new Quantity(3));

        // Assert
        Assert.Equal(5, result.Value);
        Assert.Equal(2, quantity.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Create_WhenQuantityIsInvalid_ThrowsException(
        int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Quantity(value));
    }

    [Fact]
    public void IncreaseBy_WhenQuantityOverflows_ThrowsException()
    {
        var quantity = new Quantity(int.MaxValue);

        Assert.Throws<OverflowException>(
            () => quantity.IncreaseBy(new Quantity(1)));
    }
}