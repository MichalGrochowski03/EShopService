using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class InvalidQuantityException : DomainException
{
    public int AttemptedQuantity { get; }

    public InvalidQuantityException(int attemptedQuantity)
        : base(
            "order.invalid_quantity",
            $"Quantity must be between 1 and 99, but was {attemptedQuantity}.")
    {
        AttemptedQuantity = attemptedQuantity;
    }
}