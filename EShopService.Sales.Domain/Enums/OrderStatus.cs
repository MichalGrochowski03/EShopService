using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Domain.Enums;

public enum OrderStatus
{
    Draft,
    Placed,
    Approved,
    Rejected,
    Paid,
    Cancelled
}