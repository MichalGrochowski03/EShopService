using EShopService.Sales.Application.DTOs;
using EShopService.Sales.Application.Services;
using EShopService.Sales.Domain.Exceptions;
using EShopService.Sales.Presentation.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EShopService.Sales.Presentation.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(
                request.CustomerId,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetOrder),
                new { orderId = order.OrderId },
                order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

    [HttpGet("{orderId:guid}")]
    public async Task<ActionResult<OrderDto>> GetOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderAsync(
            orderId, cancellationToken);

        if (order is null)
        {
            return NotFound(new
            {
                code = "order.not_found",
                message = $"Order '{orderId}' was not found."
            });
        }

        return Ok(order);
    }

    [HttpPost("{orderId:guid}/items")]
    public async Task<ActionResult<OrderDto>> AddProduct(
        Guid orderId,
        [FromBody] AddProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderService.AddProductAsync(
                orderId,
                request.ProductId,
                request.ProductName,
                request.UnitPrice,
                request.Quantity,
                cancellationToken);

            return Ok(order);
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

    [HttpPost("{orderId:guid}/delivery")]
    public async Task<ActionResult<OrderDto>> SelectDeliveryMethod(
        Guid orderId,
        [FromBody] SelectDeliveryMethodRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order =
                await _orderService.SelectDeliveryMethodAsync(
                    orderId,
                    request.DeliveryMethod,
                    cancellationToken);

            return Ok(order);
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

    [HttpPost("{orderId:guid}/place")]
    public async Task<ActionResult<OrderDto>> PlaceOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderService.PlaceOrderAsync(
                orderId,
                cancellationToken);

            return Ok(order);
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAllOrders(
    CancellationToken cancellationToken)
    {
        var orders = await _orderService
            .GetAllOrdersAsync(cancellationToken);

        return Ok(orders);
    }

    [HttpDelete("{orderId:guid}")]
    public async Task<IActionResult> DeleteOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _orderService.DeleteOrderAsync(
                orderId,
                cancellationToken);

            return NoContent();
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
    }
    private ActionResult MapDomainException(
        DomainException ex) => ex switch
        {
            OrderNotFoundException notFound => NotFound(new
            {
                code = notFound.Code,
                message = notFound.Message,
                orderId = notFound.OrderId
            }),

            InvalidQuantityException quantity => BadRequest(new
            {
                code = quantity.Code,
                message = quantity.Message,
                attemptedQuantity = quantity.AttemptedQuantity
            }),

            InvalidPriceException price => BadRequest(new
            {
                code = price.Code,
                message = price.Message,
                attemptedPrice = price.AttemptedPrice
            }),

            EmptyOrderException empty => UnprocessableEntity(new
            {
                code = empty.Code,
                message = empty.Message,
                orderId = empty.OrderId
            }),

            DeliveryMethodRequiredException delivery =>
                UnprocessableEntity(new
                {
                    code = delivery.Code,
                    message = delivery.Message,
                    orderId = delivery.OrderId
                }),

            InvalidOrderStatusException status =>
                UnprocessableEntity(new
                {
                    code = status.Code,
                    message = status.Message,
                    currentStatus = status.CurrentStatus.ToString(),
                    attemptedOperation = status.AttemptedOperation
                }),

            _ => UnprocessableEntity(new
            {
                code = ex.Code,
                message = ex.Message
            })
        };
}