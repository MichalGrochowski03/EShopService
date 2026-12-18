using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Domain.Strategies;

public interface IShippingCostStrategy
{
    DeliveryMethod Method { get; }

    Money CalculateCost();
}