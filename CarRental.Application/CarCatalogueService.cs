using CarRental.Domain;

namespace CarRental.Application;

public sealed class CarCatalogueService
{
    private readonly ICarRepository carRepository;

    public CarCatalogueService(ICarRepository carRepository)
    {
        this.carRepository = carRepository;
    }

    public IReadOnlyCollection<Car> GetAllCars() => carRepository.GetAll();

    public Car GetCarById(int carId) =>
        carRepository.GetById(carId) ?? throw new KeyNotFoundException($"Car {carId} was not found.");
}
