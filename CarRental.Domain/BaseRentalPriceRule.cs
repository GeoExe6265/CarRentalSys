namespace CarRental.Domain;

public sealed class BaseRentalPriceRule : IRentalPriceRule
{
    public decimal Apply(Car car, RentalPeriod period, decimal currentPrice)
    {
        return car.PricePerDay * period.GetDays();
    }
}