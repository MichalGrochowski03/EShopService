using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class DeliveryMethodRequiredException : DomainException
{
    public Guid OrderId { get; }

    public DeliveryMethodRequiredException(Guid orderId)
        : base(
            "order.delivery_method_required",
            $"Order '{orderId}' requires a delivery method.")
    {
        OrderId = orderId;
    }
}