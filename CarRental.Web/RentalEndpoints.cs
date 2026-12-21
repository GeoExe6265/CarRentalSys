using CarRental.Application;
using CarRental.Domain;

namespace CarRental.Web;

internal static class RentalEndpoints
{
    public static void MapRentalEndpoints(this WebApplication app)
    {
        var rentals = app.MapGroup("/rentals");

        rentals.MapGet("", (RentalManagementService managementService) => Results.Ok(managementService.GetAllRentals()));
        rentals.MapGet("/{id:int}", GetRentalById).WithName(nameof(GetRentalById));
        rentals.MapPost("", CreateRental);
        rentals.MapPost("/{id:int}/start", (int id, RentalManagementService managementService) =>
            ChangeRentalStatus(id, managementService.StartRental));
        rentals.MapPost("/{id:int}/complete", (int id, RentalManagementService managementService) =>
            ChangeRentalStatus(id, managementService.CompleteRental));
        rentals.MapPost("/{id:int}/cancel", (int id, RentalManagementService managementService) =>
            ChangeRentalStatus(id, managementService.CancelRental));
    }

    private static IResult GetRentalById(int id, RentalManagementService managementService)
    {
        try
        {
            return Results.Ok(managementService.GetRentalById(id));
        }
        catch (KeyNotFoundException exception)
        {
            return Results.NotFound(new { error = exception.Message });
        }
    }

    private static IResult ChangeRentalStatus(int id, Func<int, Rental> changeStatus)
    {
        try
        {
            return Results.Ok(changeStatus(id));
        }
        catch (KeyNotFoundException exception)
        {
            return Results.NotFound(new { error = exception.Message });
        }
        catch (Exception exception) when (exception is DomainException or InvalidOperationException)
        {
            return Results.Conflict(new { error = exception.Message });
        }
    }

    private static IResult CreateRental(CreateRentalBody body, CreateRentalService createRentalService)
    {
        if (body.Start is not DateTime start || body.End is not DateTime end)
            return Results.BadRequest(new { error = "Укажите дату и время начала и конца аренды." });

        try
        {
            var request = new CreateRentalRequest(body.UserId, body.CarId, start, end);
            var rental = createRentalService.Create(request);
            return Results.CreatedAtRoute(nameof(GetRentalById), new { id = rental.Id }, rental);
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

    private sealed record CreateRentalBody(string UserId, int CarId, DateTime? Start, DateTime? End);
}
