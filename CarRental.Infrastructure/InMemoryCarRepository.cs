using CarRental.Application;
using CarRental.Domain;

namespace CarRental.Infrastructure;

public sealed class InMemoryCarRepository : ICarRepository
{
    private readonly Dictionary<int, Car> cars;

    public InMemoryCarRepository()
    {
        var maintenanceCar = new Car("Honda", "Civic", 2021, 45m);
        maintenanceCar.SendToMaintenance();

        cars = new Dictionary<int, Car>
        {
            [1] = new Car("Toyota", "Camry", 2022, 50m),
            [2] = maintenanceCar
        };
    }

    public Car? GetById(int carId) => cars.GetValueOrDefault(carId);
}
