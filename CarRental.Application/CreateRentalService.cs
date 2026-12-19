using CarRental.Domain;

namespace CarRental.Application;

public sealed class CreateRentalService
{
    private readonly ICarRepository carRepository;
    private readonly IRentalRepository rentalRepository;

    public CreateRentalService(ICarRepository carRepository, IRentalRepository rentalRepository)
    {
        this.carRepository = carRepository;
        this.rentalRepository = rentalRepository;
    }

    public Rental Create(CreateRentalRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var car = carRepository.GetById(request.CarId)
            ?? throw new KeyNotFoundException($"Car {request.CarId} was not found.");

        if (!car.CanBeRented())
            throw new InvalidOperationException($"Car {request.CarId} cannot be rented in status {car.Status}.");

        var period = new RentalPeriod(request.Start, request.End);
        var rentals = rentalRepository.GetByCarId(request.CarId);
        var hasBlockingOverlap = rentals.Any(rental =>
            rental.Status is (RentalStatus.Created or RentalStatus.Active) && rental.Period.Overlaps(period));

        if (hasBlockingOverlap)
            throw new InvalidOperationException($"Car {request.CarId} already has a booking during the requested period.");

        var totalPrice = car.PricePerDay * period.GetDays();

        var rentalId = rentalRepository.GetNextId();
        var rental = new Rental(rentalId, request.UserId, request.CarId, period, totalPrice);

        rentalRepository.Add(rental);
        return rental;
    }
}
