namespace CarRental.Domain;

public sealed class RentalPeriod : IEquatable<RentalPeriod>
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public RentalPeriod(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new DomainException("Дата окончания аренды должна быть позже даты начала.");

        Start = start;
        End = end;
    }

    public int GetDays()
    {
        var fullDays = Math.DivRem((End - Start).Ticks, TimeSpan.TicksPerDay, out var remainingTicks);
        return (int)fullDays + (remainingTicks > 0 ? 1 : 0);
    }

    public bool Overlaps(RentalPeriod other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start < other.End && other.Start < End;
    }

    public bool Equals(RentalPeriod? other) =>
        other is not null && Start == other.Start && End == other.End;

    public override bool Equals(object? obj) => Equals(obj as RentalPeriod);

    public override int GetHashCode() => HashCode.Combine(Start, End);

    public static bool operator ==(RentalPeriod? left, RentalPeriod? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(RentalPeriod? left, RentalPeriod? right) => !(left == right);

    public override string ToString() => $"{Start:yyyy-MM-dd HH:mm} — {End:yyyy-MM-dd HH:mm}";
}
