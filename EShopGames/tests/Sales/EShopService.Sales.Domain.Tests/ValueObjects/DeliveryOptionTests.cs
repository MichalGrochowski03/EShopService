using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.ValueObjects;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class DeliveryOptionTests
{
    [Fact]
    public void ChangeFee_WhenFeeIsValid_ReturnsNewOption()
    {
        // Arrange
        var delivery = new DeliveryOption(
            DeliveryMethod.Courier,
            new Money(20m));

        // Act
        var result = delivery.ChangeFee(new Money(10m));

        // Assert
        Assert.Equal(DeliveryMethod.Courier, result.Method);
        Assert.Equal(10m, result.Fee.Amount);
        Assert.Equal(20m, delivery.Fee.Amount);
    }

    [Fact]
    public void Create_WhenMethodIsInvalid_ThrowsException()
    {
        // Arrange
        var method = (DeliveryMethod)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new DeliveryOption(method, new Money(20m)));
    }

    [Fact]
    public void Create_WhenFeeIsNull_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new DeliveryOption(
                DeliveryMethod.Courier, null!));
    }

    [Fact]
    public void Create_WhenFeeIsZero_AllowsFreeDelivery()
    {
        // Arrange & Act
        var delivery = new DeliveryOption(
            DeliveryMethod.PickupPoint,
            new Money(0m));

        // Assert
        Assert.Equal(0m, delivery.Fee.Amount);
    }
}