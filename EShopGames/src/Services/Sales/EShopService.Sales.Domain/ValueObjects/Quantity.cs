using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.ValueObjects;

public sealed record Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        if (value < 1)
            throw new ArgumentOutOfRangeException(nameof(value));

        Value = value;
    }

    public Quantity IncreaseBy(Quantity additional)
    {
        ArgumentNullException.ThrowIfNull(additional);

        return new Quantity(
            checked(Value + additional.Value));
    }
}