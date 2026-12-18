using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;

namespace EShopService.Sales.Domain.ValueObjects;

public sealed record DeliveryOption
{
    public DeliveryMethod Method { get; }
    public Money Fee { get; }

    public DeliveryOption(DeliveryMethod method, Money fee)
    {
        if (!Enum.IsDefined(method))
            throw new ArgumentException(
                "Unsupported delivery method.");

        ArgumentNullException.ThrowIfNull(fee);

        Method = method;
        Fee = fee;
    }

    public DeliveryOption ChangeFee(Money newFee)
    {
        return new DeliveryOption(Method, newFee);
    }
}