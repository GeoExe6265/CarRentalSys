using CarRental.Domain;

namespace CarRental.Application;

public sealed class RentalManagementService
{
    private readonly IRentalRepository rentalRepository;
    private readonly INotificationSender notificationSender;

    public RentalManagementService(
        IRentalRepository rentalRepository,
        INotificationSender notificationSender)
    {
        this.rentalRepository = rentalRepository;
        this.notificationSender = notificationSender;
    }

    public IReadOnlyCollection<Rental> GetAllRentals() => rentalRepository.GetAll();

    public Rental GetRentalById(int rentalId) =>
        rentalRepository.GetById(rentalId) ?? throw new KeyNotFoundException($"Rental {rentalId} was not found.");

    public Rental StartRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Start();

        notificationSender.Send($"Аренда №{rentalId} началась.");

        return rental;
    }

    public Rental CompleteRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Complete();

        notificationSender.Send($"Аренда №{rentalId} завершена.");

        return rental;
    }

    public Rental CancelRental(int rentalId)
    {
        var rental = GetRentalById(rentalId);
        rental.Cancel();

        notificationSender.Send($"Аренда №{rentalId} отменена.");

        return rental;
    }
}