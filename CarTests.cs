using Xunit;

namespace CarRental.Domain.Tests;

public class CarTests
{
    [Fact]
    public void NewCar_IsAvailableAndCanBeRented()
    {
        var car = CreateCar();
        Assert.Equal(CarStatus.Available, car.Status);
        Assert.True(car.CanBeRented());
    }

    [Fact]
    public void CarInMaintenance_CannotBeRented()
    {
        var car = CreateCar();
        car.SendToMaintenance();
        Assert.Equal(CarStatus.Maintenance, car.Status);
        Assert.False(car.CanBeRented());
    }

    [Fact]
    public void UnavailableCar_CannotBeRented()
    {
        var car = CreateCar();
        car.MakeUnavailable();
        Assert.Equal(CarStatus.Unavailable, car.Status);
        Assert.False(car.CanBeRented());
    }

    [Fact]
    public void MakeAvailable_ReturnsCarToRental()
    {
        var car = CreateCar();
        car.SendToMaintenance();
        car.MakeAvailable();
        Assert.True(car.CanBeRented());
    }

    [Theory]
    [InlineData("", "Camry", 2022, 50)]
    [InlineData("Toyota", " ", 2022, 50)]
    [InlineData("Toyota", "Camry", 1800, 50)]
    [InlineData("Toyota", "Camry", 2022, 0)]
    [InlineData("Toyota", "Camry", 2022, -10)]
    public void Create_WithInvalidData_Throws(string brand, string model, int year, int price)
    {
        Assert.Throws<DomainException>(() => new Car(1, brand, model, year, price));
    }

    [Fact]
    public void Create_WithPositiveId_SetsId()
    {
        var car = new Car(17, "Toyota", "Camry", 2022, 50m);
        Assert.Equal(17, car.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidId_Throws(int id)
    {
        Assert.Throws<DomainException>(() => new Car(id, "Toyota", "Camry", 2022, 50m));
    }

    private static Car CreateCar() => new(1, "Toyota", "Camry", 2022, 50m);
}
