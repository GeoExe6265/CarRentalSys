using CarRental.Infrastructure;
using Xunit;

namespace CarRental.Application.Tests;

public sealed class InMemoryCarRepositoryTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void GetById_ForSeededCar_ReturnsCarWithMatchingId(int carId)
    {
        var repository = new InMemoryCarRepository();

        var car = repository.GetById(carId);

        Assert.NotNull(car);
        Assert.Equal(carId, car.Id);
    }
}
