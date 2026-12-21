using CarRental.Application;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Infrastructure;

public sealed class PostgresCarRepository(CarRentalDbContext dbContext) : ICarRepository
{
    public IReadOnlyCollection<Car> GetAll() => dbContext.Cars.AsNoTracking().OrderBy(car => car.Id).ToArray();

    public Car? GetById(int carId) => dbContext.Cars.AsNoTracking().SingleOrDefault(car => car.Id == carId);
}
