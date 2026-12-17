using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Enums;

namespace EShopService.Sales.Domain.Exceptions;

public sealed class InvalidOrderStatusException : DomainException
{
    public OrderStatus CurrentStatus { get; }
    public string AttemptedOperation { get; }

    public InvalidOrderStatusException(
        OrderStatus currentStatus,
        string attemptedOperation)
        : base(
            "order.invalid_status",
            $"Operation '{attemptedOperation}' is not allowed for status '{currentStatus}'.")
    {
        CurrentStatus = currentStatus;
        AttemptedOperation = attemptedOperation;
    }
}