using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class OrderNotFoundException : DomainException
{
    public Guid OrderId { get; }

    public OrderNotFoundException(Guid orderId)
        : base(
            "order.not_found",
            $"Order '{orderId}' was not found.")
    {
        OrderId = orderId;
    }
}