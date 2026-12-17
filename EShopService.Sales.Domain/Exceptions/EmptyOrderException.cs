using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class EmptyOrderException : DomainException
{
    public Guid OrderId { get; }

    public EmptyOrderException(Guid orderId)
        : base(
            "order.empty",
            $"Order '{orderId}' cannot be placed without products.")
    {
        OrderId = orderId;
    }
}