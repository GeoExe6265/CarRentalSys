using CarRental.Application;
using CarRental.Domain;

namespace CarRental.Infrastructure;

public sealed class InMemoryCarRepository : ICarRepository
{
    private readonly Dictionary<int, Car> cars;

    public InMemoryCarRepository()
    {
        var availableCar = new Car(1, "Toyota", "Camry", 2022, 50m);
        var maintenanceCar = new Car(2, "Honda", "Civic", 2021, 45m);
        maintenanceCar.SendToMaintenance();

        cars = new Dictionary<int, Car>
        {
            [availableCar.Id] = availableCar,
            [maintenanceCar.Id] = maintenanceCar
        };
    }

    public IReadOnlyCollection<Car> GetAll() => cars.Values.ToArray();

    public Car? GetById(int carId) => cars.GetValueOrDefault(carId);
}
