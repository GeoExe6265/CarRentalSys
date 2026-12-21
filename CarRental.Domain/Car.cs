namespace CarRental.Domain;

public class Car
{
    public int Id { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public decimal PricePerDay { get; private set; }
    public CarStatus Status { get; private set; }

    public Car(int id, string brand, string model, int year, decimal pricePerDay)
    {
        if (id <= 0)
            throw new DomainException("Идентификатор автомобиля должен быть больше нуля.");
        if (string.IsNullOrWhiteSpace(brand))
            throw new DomainException("Марка автомобиля не может быть пустой.");
        if (string.IsNullOrWhiteSpace(model))
            throw new DomainException("Модель автомобиля не может быть пустой.");
        if (year < 1886 || year > DateTime.UtcNow.Year + 1)
            throw new DomainException("Некорректный год выпуска автомобиля.");
        if (pricePerDay <= 0)
            throw new DomainException("Цена за день должна быть больше нуля.");

        Id = id;
        Brand = brand.Trim();
        Model = model.Trim();
        Year = year;
        PricePerDay = pricePerDay;
        Status = CarStatus.Available;
    }

    public bool CanBeRented() => Status == CarStatus.Available;

    public void SendToMaintenance() => Status = CarStatus.Maintenance;

    public void MakeAvailable() => Status = CarStatus.Available;

    public void MakeUnavailable() => Status = CarStatus.Unavailable;
}
