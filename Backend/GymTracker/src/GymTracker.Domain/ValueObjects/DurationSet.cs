namespace GymTracker.Domain.ValueObjects;

public sealed record DurationSet
{
    public int DurationSeconds { get; }
    public decimal? AddedWeightKg { get; }

    public DurationSet(int durationSeconds, decimal? addedWeightKg = null)
    {
        if (durationSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds), "Duration cannot be negative.");
        }

        if (addedWeightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(addedWeightKg), "Added weight cannot be negative.");
        }

        DurationSeconds = durationSeconds;
        AddedWeightKg = addedWeightKg;
    }
}