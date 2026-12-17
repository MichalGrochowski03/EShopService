using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Application.DTOs;

public sealed record OrderDto(
    Guid OrderId,
    Guid CustomerId,
    IReadOnlyList<OrderItemDto> Items,
    string? DeliveryMethod,
    string Status,
    decimal TotalAmount);