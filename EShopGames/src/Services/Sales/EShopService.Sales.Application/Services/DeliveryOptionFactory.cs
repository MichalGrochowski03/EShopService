using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.Strategies;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Application.Services;

public static class DeliveryOptionFactory
{
    private static readonly IShippingCostStrategy[] Strategies =
    {
        new CourierShippingCostStrategy(),
        new PickupPointShippingCostStrategy()
    };

    public static DeliveryOption Create(string deliveryMethod)
    {
        if (string.IsNullOrWhiteSpace(deliveryMethod))
        {
            throw new ArgumentException(
                "Delivery method cannot be empty.");
        }

        var strategy = Strategies.FirstOrDefault(s =>
            string.Equals(
                s.Method.ToString(),
                deliveryMethod.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (strategy is null)
        {
            throw new ArgumentException(
                "Unsupported delivery method.");
        }

        return new DeliveryOption(
            strategy.Method,
            strategy.CalculateCost());
    }
}