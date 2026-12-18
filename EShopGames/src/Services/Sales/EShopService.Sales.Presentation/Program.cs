using EShopService.Sales.Application.Services;
using EShopService.Sales.Infrastructure;
using EShopService.Sales.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddInfrastructure(
    builder.Configuration);

builder.Services.AddScoped<
    IOrderService,
    OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<ISalesDataSeeder>();

    await seeder.SeedAsync();   
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();