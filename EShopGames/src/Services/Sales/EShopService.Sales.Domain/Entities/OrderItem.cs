using EShopService.Sales.Domain.Exceptions;
using EShopService.Sales.Domain.Identifiers;
using EShopService.Sales.Domain.ValueObjects;

namespace EShopService.Sales.Domain.Entities;

public sealed class OrderItem
{
    public const int MaxQuantityPerLine = 99;

    public ProductId ProductId { get; private set; } = null!;

    public string ProductName { get; private set; } = null!;

    public Money UnitPrice { get; private set; } = null!;

    public Quantity Quantity { get; private set; } = null!;

    public decimal LineTotal =>
        UnitPrice.Amount * Quantity.Value;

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

        var line = new OrderLine(
            new ProductId(productId),
            new Quantity(quantity),
            new Money(unitPrice));

        ProductId = line.ProductId;
        ProductName = productName.Trim();
        UnitPrice = line.UnitPrice;
        Quantity = line.Quantity;
    }

    internal static void ValidateProduct(
        Guid productId,
        string productName,
        decimal unitPrice)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "ProductId cannot be empty.",
                nameof(productId));

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException(
                "Product name cannot be empty.",
                nameof(productName));

        if (unitPrice <= 0 ||
            decimal.Round(unitPrice, 2) != unitPrice)
        {
            throw new InvalidPriceException(unitPrice);
        }
    }

    internal void IncreaseQuantity(int additionalQuantity)
    {
        ValidateQuantity(additionalQuantity);

        int newQuantity = Quantity.Value + additionalQuantity;

        ValidateQuantity(newQuantity);

        var line = new OrderLine(
            ProductId,
            Quantity,
            UnitPrice);

        Quantity = line
            .IncreaseQuantity(new Quantity(additionalQuantity))
            .Quantity;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity < 1 || quantity > MaxQuantityPerLine)
            throw new InvalidQuantityException(quantity);
    }
}