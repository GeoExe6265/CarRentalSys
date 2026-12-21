using CarRental.Domain;

namespace CarRental.Application;

public sealed class RentalManagementService
{
    private readonly IRentalRepository rentalRepository;

    public RentalManagementService(IRentalRepository rentalRepository)
    {
        this.rentalRepository = rentalRepository;
    }

    public IReadOnlyCollection<Rental> GetAllRentals() => rentalRepository.GetAll();

    public Rental GetRentalById(int rentalId) =>
        rentalRepository.GetById(rentalId) ?? throw new KeyNotFoundException($"Rental {rentalId} was not found.");

    public Rental StartRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Start();
        rentalRepository.SaveChanges();
        return rental;
    }

    public Rental CompleteRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Complete();
        rentalRepository.SaveChanges();
        return rental;
    }

    public Rental CancelRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Cancel();
        rentalRepository.SaveChanges();
        return rental;
    }
}
