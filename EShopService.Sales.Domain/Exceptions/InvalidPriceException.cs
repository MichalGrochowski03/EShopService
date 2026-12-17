using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class InvalidPriceException : DomainException
{
    public decimal AttemptedPrice { get; }

    public InvalidPriceException(decimal attemptedPrice)
        : base(
            "order.invalid_price",
            $"Unit price must be greater than zero, but was {attemptedPrice}.")
    {
        AttemptedPrice = attemptedPrice;
    }
}