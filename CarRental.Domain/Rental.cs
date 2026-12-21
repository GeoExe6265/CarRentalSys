namespace CarRental.Domain;

public class Rental
{
    public int Id { get; private set; }
    public string UserId { get; private set; }
    public int CarId { get; private set; }
    public RentalPeriod Period { get; private set; }
    public decimal TotalPrice { get; private set; }
    public RentalStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Rental()
    {
        // EF Core fills these properties when materializing a stored rental.
        UserId = null!;
        Period = null!;
    }

    public Rental(int id, string userId, int carId, RentalPeriod period, decimal totalPrice, DateTime? createdAt = null)
    {
        if (id <= 0)
            throw new DomainException("Идентификатор аренды должен быть больше нуля.");
        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("Не указан пользователь.");
        if (carId <= 0)
            throw new DomainException("Не указан автомобиль.");
        ArgumentNullException.ThrowIfNull(period);
        if (totalPrice < 0)
            throw new DomainException("Стоимость аренды не может быть отрицательной.");

        Id = id;
        UserId = userId;
        CarId = carId;
        Period = period;
        TotalPrice = totalPrice;
        Status = RentalStatus.Created;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == RentalStatus.Completed)
            throw new DomainException("Завершённую аренду нельзя отменить.");
        if (Status == RentalStatus.Cancelled)
            throw new DomainException("Аренда уже отменена.");

        Status = RentalStatus.Cancelled;
    }

    public void Start()
    {
        if (Status != RentalStatus.Created)
            throw new DomainException($"Нельзя начать аренду в статусе {Status}.");

        Status = RentalStatus.Active;
    }

    public void Complete()
    {
        if (Status != RentalStatus.Active)
            throw new DomainException($"Нельзя завершить аренду в статусе {Status}.");

        Status = RentalStatus.Completed;
    }
}
