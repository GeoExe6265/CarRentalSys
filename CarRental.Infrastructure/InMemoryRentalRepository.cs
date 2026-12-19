using System.Collections.Concurrent;
using CarRental.Application;
using CarRental.Domain;

namespace CarRental.Infrastructure;

public sealed class InMemoryRentalRepository : IRentalRepository
{
    private readonly ConcurrentQueue<Rental> rentals = new();

    private long lastRentalId;

    public IReadOnlyCollection<Rental> GetAll() => rentals.ToArray();

    public Rental? GetById(int rentalId) => rentals.FirstOrDefault(rental => rental.Id == rentalId);

    public IReadOnlyCollection<Rental> GetByCarId(int carId) =>
        rentals.Where(rental => rental.CarId == carId).ToArray();

    public int GetNextId() => checked((int)Interlocked.Increment(ref lastRentalId));

    public void Add(Rental rental) => rentals.Enqueue(rental);
}
