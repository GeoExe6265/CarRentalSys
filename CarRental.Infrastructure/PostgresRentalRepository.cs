using System.Data;
using CarRental.Application;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Infrastructure;

public sealed class PostgresRentalRepository(CarRentalDbContext dbContext) : IRentalRepository
{
    public IReadOnlyCollection<Rental> GetAll() =>
        dbContext.Rentals.AsNoTracking().OrderBy(rental => rental.Id).ToArray();

    public Rental? GetById(int rentalId) => dbContext.Rentals.SingleOrDefault(rental => rental.Id == rentalId);

    public IReadOnlyCollection<Rental> GetByCarId(int carId) =>
        dbContext.Rentals.AsNoTracking().Where(rental => rental.CarId == carId).ToArray();

    public int GetNextId() =>
        dbContext.Database.SqlQueryRaw<int>("SELECT nextval('rental_ids')::integer AS \"Value\"").Single();

    public void Add(Rental rental)
    {
        if (rental.Period.Start.Ticks % TimeSpan.TicksPerMicrosecond != 0 ||
            rental.Period.End.Ticks % TimeSpan.TicksPerMicrosecond != 0)
            throw new DomainException("Укажите время начала и конца аренды с точностью до микросекунды.");

        dbContext.Rentals.Add(rental);
        SaveChanges();
    }

    public void SaveChanges()
    {
        try
        {
            dbContext.SaveChanges();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new InvalidOperationException("Состояние аренды уже изменилось. Повторите операцию.", exception);
        }
    }

    public Rental ExecuteForCar(int carId, Func<Rental> operation)
    {
        using var transaction = dbContext.Database.BeginTransaction(IsolationLevel.ReadCommitted);
        // Hold the car lock until the overlap check and rental insert both finish.
        dbContext.Database.ExecuteSqlInterpolated($"SELECT 1 FROM \"Cars\" WHERE \"Id\" = {carId} FOR UPDATE");
        var rental = operation();
        transaction.Commit();
        return rental;
    }
}
