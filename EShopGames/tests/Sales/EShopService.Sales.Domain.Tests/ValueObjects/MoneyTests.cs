using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void Add_WhenAmountsAreValid_ReturnsSum()
    {
        // Arrange
        var first = new Money(20m);
        var second = new Money(5m);

        // Act
        var result = first.Add(second);

        // Assert
        Assert.Equal(25m, result.Amount);
        Assert.Equal("PLN", result.Currency);
        Assert.Equal(20m, first.Amount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_WhenAmountIsNegative_ThrowsException(
        decimal amount)
    {
        // Arrange & Act
        var exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Money(amount));

        // Assert
        Assert.Equal("amount", exception.ParamName);
    }

    [Fact]
    public void Create_WhenCurrencyIsNotPln_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Money(100m, "EUR"));
    }

    [Fact]
    public void Create_WhenAmountHasTooManyDecimalPlaces_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Money(10.123m));
    }

    [Fact]
    public void Create_WhenAmountIsZero_ReturnsValidMoney()
    {
        var money = new Money(0m);

        Assert.Equal(0m, money.Amount);
    }
}