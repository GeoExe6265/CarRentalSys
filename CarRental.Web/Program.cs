using CarRental.Application;
using CarRental.Domain;
using CarRental.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICarRepository, InMemoryCarRepository>();
builder.Services.AddSingleton<IRentalRepository, InMemoryRentalRepository>();
builder.Services.AddScoped<CreateRentalService>();

var app = builder.Build();

app.MapPost("/rentals", CreateRental);

app.Run();

static IResult CreateRental(CreateRentalRequest request, CreateRentalService createRentalService)
{
    try
    {
        var rental = createRentalService.Create(request);
        return Results.Json(rental, statusCode: StatusCodes.Status201Created);
    }
    catch (KeyNotFoundException exception)
    {
        return Results.NotFound(new { error = exception.Message });
    }
    catch (DomainException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new { error = exception.Message });
    }
}
