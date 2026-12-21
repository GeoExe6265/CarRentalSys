namespace CarRental.Domain;

public interface IRentalPriceRule
{
    decimal Apply(Car car, RentalPeriod period, decimal currentPrice);
}