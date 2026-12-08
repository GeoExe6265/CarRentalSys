using System.Collections.Concurrent;
using CarRental.Application;
using CarRental.Domain;

namespace CarRental.Infrastructure;

public sealed class InMemoryRentalRepository : IRentalRepository
{
    private readonly ConcurrentQueue<Rental> rentals = new();

    public IReadOnlyCollection<Rental> GetByCarId(int carId) =>
        rentals.Where(rental => rental.CarId == carId).ToArray();

    public void Add(Rental rental) => rentals.Enqueue(rental);
}
