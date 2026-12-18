using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Identifiers;

public sealed record PaymentId
{
    public Guid Value { get; }

    public PaymentId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                "PaymentId cannot be empty.", nameof(value));

        Value = value;
    }
}