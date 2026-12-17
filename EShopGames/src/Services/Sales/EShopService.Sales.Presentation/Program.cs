using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Application.Services;
using EShopService.Sales.Presentation.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Rejestracja kontrolerów Web API
builder.Services.AddControllers();

// Rejestracja zale¿noœci
builder.Services.AddSingleton<
    IOrderRepository,
    InMemoryOrderRepository>();

builder.Services.AddScoped<
    IOrderService,
    OrderService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();