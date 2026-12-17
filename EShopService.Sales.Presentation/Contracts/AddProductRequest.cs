namespace EShopService.Sales.Presentation.Contracts;

public sealed record AddProductRequest(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);