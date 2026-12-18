using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EShopService.Sales.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency = "PLN")
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (decimal.Round(amount, 2) != amount)
            throw new ArgumentException(
                "Amount must have at most two decimal places.");

        if (currency != "PLN")
            throw new ArgumentException(
                "Only PLN currency is supported.");

        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new Money(Amount + other.Amount, Currency);
    }
}