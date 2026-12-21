using CarRental.Domain;

namespace CarRental.Application;

public interface IRentalRepository
{
    IReadOnlyCollection<Rental> GetAll();
    Rental? GetById(int rentalId);
    IReadOnlyCollection<Rental> GetByCarId(int carId);
    int GetNextId();
    void Add(Rental rental);
    void SaveChanges();
    Rental ExecuteForCar(int carId, Func<Rental> operation);
}
