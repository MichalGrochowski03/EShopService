using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Domain.Strategies;

public sealed class CourierShippingCostStrategy
    : IShippingCostStrategy
{
    public DeliveryMethod Method =>
        DeliveryMethod.Courier;

    public Money CalculateCost()
    {
        return new Money(20m);
    }
}