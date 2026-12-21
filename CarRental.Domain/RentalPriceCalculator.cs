namespace CarRental.Domain.Pricing;

public sealed class RentalPriceCalculator : IRentalPriceCalculator
{
    private readonly IEnumerable<IRentalPriceRule> rules;

    public RentalPriceCalculator(IEnumerable<IRentalPriceRule> rules)
    {
        this.rules = rules;
    }

    public decimal Calculate(Car car, RentalPeriod period)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(period);

        decimal totalPrice = 0;

        foreach (var rule in rules)
        {
            totalPrice = rule.Apply(car, period, totalPrice);
        }

        return totalPrice;
    }
}