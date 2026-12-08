using CarRental.Domain;

namespace CarRental.Application;

public interface IRentalRepository
{
    IReadOnlyCollection<Rental> GetByCarId(int carId);
    void Add(Rental rental);
}
