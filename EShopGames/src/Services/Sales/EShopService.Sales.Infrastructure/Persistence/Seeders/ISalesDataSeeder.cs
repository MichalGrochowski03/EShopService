using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopService.Sales.Infrastructure.Persistence.Seeders;

public interface ISalesDataSeeder
{
    Task SeedAsync(
        CancellationToken cancellationToken = default);
}