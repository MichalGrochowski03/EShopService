using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Identifiers;

namespace EShopService.Sales.Domain.ValueObjects;

public sealed record OrderLine
{
    public ProductId ProductId { get; }
    public Quantity Quantity { get; }
    public Money UnitPrice { get; }

    public Money LineTotal =>
        new Money(UnitPrice.Amount * Quantity.Value);

    public OrderLine(
        ProductId productId,
        Quantity quantity,
        Money unitPrice)
    {
        ArgumentNullException.ThrowIfNull(productId);
        ArgumentNullException.ThrowIfNull(quantity);
        ArgumentNullException.ThrowIfNull(unitPrice);

        // Sprawdzenie, czy wartość pozycji nie przekracza
        // dopuszczalnego zakresu decimal.
        _ = unitPrice.Amount * quantity.Value;

        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public OrderLine IncreaseQuantity(Quantity additional)
    {
        return new OrderLine(
            ProductId,
            Quantity.IncreaseBy(additional),
            UnitPrice);
    }
}