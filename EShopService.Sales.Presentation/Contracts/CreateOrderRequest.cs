namespace EShopService.Sales.Presentation.Contracts;

public sealed record CreateOrderRequest(
    Guid CustomerId);