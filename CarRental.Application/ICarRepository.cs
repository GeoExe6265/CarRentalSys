using CarRental.Domain;

namespace CarRental.Application;

public interface ICarRepository
{
    Car? GetById(int carId);
}
