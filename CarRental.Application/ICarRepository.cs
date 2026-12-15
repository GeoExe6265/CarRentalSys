using CarRental.Domain;

namespace CarRental.Application;

public interface ICarRepository
{
    IReadOnlyCollection<Car> GetAll();
    Car? GetById(int carId);
}
