namespace CarRental.Domain;

public interface IRentalPriceCalculator
{
    decimal Calculate(Car car, RentalPeriod period);
}