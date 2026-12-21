using CarRental.Application;
using CarRental.Infrastructure;
using CarRental.Web;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CarRental")
    ?? throw new InvalidOperationException("Set the ConnectionStrings__CarRental environment variable.");

builder.Services.AddDbContext<CarRentalDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<ICarRepository, PostgresCarRepository>();
builder.Services.AddScoped<IRentalRepository, PostgresRentalRepository>();
builder.Services.AddScoped<CreateRentalService>();
builder.Services.AddScoped<CarCatalogueService>();
builder.Services.AddScoped<RentalManagementService>();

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
