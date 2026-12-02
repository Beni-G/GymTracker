namespace GymTracker.Domain.ValueObjects;

public sealed record WeightAndRepsSet
{
    public decimal WeightKg { get; }
    public int Reps { get; }

    public WeightAndRepsSet(decimal weightKg, int reps)
    {
        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight cannot be negative.");
        }

        if (reps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reps), "Reps must be greater than zero.");
        }

        WeightKg = weightKg;
        Reps = reps;
    }
}
