using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Identifiers;

public sealed record OrderId
{
    public Guid Value { get; }

    public OrderId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                "OrderId cannot be empty.", nameof(value));

        Value = value;
    }

    public static OrderId New()
    {
        return new OrderId(Guid.NewGuid());
    }
}