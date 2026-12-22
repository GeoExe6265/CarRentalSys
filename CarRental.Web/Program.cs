using CarRental.Application;
using CarRental.Infrastructure;
using CarRental.Web;
using CarRental.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICarRepository, InMemoryCarRepository>();
builder.Services.AddSingleton<IRentalRepository, InMemoryRentalRepository>();
builder.Services.AddScoped<CreateRentalService>();
builder.Services.AddScoped<CarCatalogueService>();
builder.Services.AddScoped<RentalManagementService>();
builder.Services.AddScoped<INotificationSender, ConsoleNotificationSender>();
builder.Services.AddScoped<IRentalPriceRule, BaseRentalPriceRule>();
builder.Services.AddScoped<IRentalPriceCalculator, RentalPriceCalculator>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/cars", (CarCatalogueService catalogueService) => Results.Ok(catalogueService.GetAllCars()));
app.MapGet("/cars/{id:int}", GetCarById);
app.MapRentalEndpoints();

app.Run();

static IResult GetCarById(int id, CarCatalogueService catalogueService)
{
    try
    {
        return Results.Ok(catalogueService.GetCarById(id));
    }
    catch (KeyNotFoundException exception)
    {
        return Results.NotFound(new { error = exception.Message });
    }
}
