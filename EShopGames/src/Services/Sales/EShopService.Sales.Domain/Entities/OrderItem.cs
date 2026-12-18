using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Exceptions;

namespace EShopService.Sales.Domain.Entities;

public sealed class OrderItem
{
    public const int MaxQuantityPerLine = 99;

    public Guid ProductId { get; private set; }

    public string ProductName { get; private set; } = null!;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;
    private OrderItem()
    {
    }

    internal OrderItem(
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        ValidateProduct(productId, productName, unitPrice);
        ValidateQuantity(quantity);

        ProductId = productId;
        ProductName = productName.Trim();
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal static void ValidateProduct(
        Guid productId,
        string productName,
        decimal unitPrice)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "ProductId cannot be empty.",
                nameof(productId));
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException(
                "Product name cannot be empty.",
                nameof(productName));
        }

        if (unitPrice <= 0)
        {
            throw new InvalidPriceException(unitPrice);
        }
    }

    internal void IncreaseQuantity(int additionalQuantity)
    {
        ValidateQuantity(additionalQuantity);

        int newQuantity = Quantity + additionalQuantity;

        ValidateQuantity(newQuantity);

        Quantity = newQuantity;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity < 1 || quantity > MaxQuantityPerLine)
        {
            throw new InvalidQuantityException(quantity);
        }
    }
}