using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Strategies;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class ShippingCostStrategyTests
{
    [Fact]
    public void Courier_ReturnsCorrectMethod()
    {
        var strategy = new CourierShippingCostStrategy();

        Assert.Equal(
            DeliveryMethod.Courier,
            strategy.Method);
    }

    [Fact]
    public void Courier_ReturnsCorrectCost()
    {
        var strategy = new CourierShippingCostStrategy();

        var cost = strategy.CalculateCost();

        Assert.Equal(20m, cost.Amount);
        Assert.Equal("PLN", cost.Currency);
    }

    [Fact]
    public void PickupPoint_ReturnsCorrectMethod()
    {
        var strategy = new PickupPointShippingCostStrategy();

        Assert.Equal(
            DeliveryMethod.PickupPoint,
            strategy.Method);
    }

    [Fact]
    public void PickupPoint_ReturnsCorrectCost()
    {
        var strategy = new PickupPointShippingCostStrategy();

        var cost = strategy.CalculateCost();

        Assert.Equal(10m, cost.Amount);
        Assert.Equal("PLN", cost.Currency);
    }
}