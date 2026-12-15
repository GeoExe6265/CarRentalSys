using CarRental.Domain;
using CarRental.Infrastructure;
using Xunit;

namespace CarRental.Application.Tests;

public sealed class CarCatalogueServiceTests
{
    private readonly CarCatalogueService catalogueService = new(new InMemoryCarRepository());

    [Fact]
    public void GetAllCars_ReturnsAllSeededCars()
    {
        var cars = catalogueService.GetAllCars();

        Assert.Equal(2, cars.Count);
        Assert.Contains(cars, car => car.Id == 1 && car.Status == CarStatus.Available);
        Assert.Contains(cars, car => car.Id == 2 && car.Status == CarStatus.Maintenance);
    }

    [Fact]
    public void GetAllCars_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
    {
        var emptyCatalogueService = new CarCatalogueService(new EmptyCarRepositoryStub());

        Assert.Empty(emptyCatalogueService.GetAllCars());
    }

    [Fact]
    public void GetCarById_WhenCarExists_ReturnsMatchingCar()
    {
        var car = catalogueService.GetCarById(2);

        Assert.Equal(2, car.Id);
        Assert.Equal("Honda", car.Brand);
        Assert.Equal("Civic", car.Model);
        Assert.Equal(CarStatus.Maintenance, car.Status);
    }

    [Fact]
    public void GetCarById_WhenCarIsMissing_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() => catalogueService.GetCarById(999));
    }

    private sealed class EmptyCarRepositoryStub : ICarRepository
    {
        public IReadOnlyCollection<Car> GetAll() => [];

        public Car? GetById(int carId) => null;
    }
}
