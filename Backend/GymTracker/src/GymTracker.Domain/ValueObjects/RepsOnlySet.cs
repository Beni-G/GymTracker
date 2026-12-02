namespace GymTracker.Domain.ValueObjects;

public sealed record RepsOnlySet
{
    public int Reps { get; }
    public decimal? AddedWeightKg { get; }

    public RepsOnlySet(int reps, decimal? addedWeightKg = null)
    {
        if (reps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reps), "Reps must be greater than zero.");
        }

        if (addedWeightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(addedWeightKg), "Added weight cannot be negative.");
        }

        Reps = reps;
        AddedWeightKg = addedWeightKg;
    }
}