namespace CarRental.Application;

public sealed record CreateRentalRequest(string UserId, int CarId, DateTime Start, DateTime End);
