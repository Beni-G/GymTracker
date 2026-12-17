using GymTracker.Domain.Entities.BaseTypes;

namespace GymTracker.Domain.Entities;

public sealed class Routine : UserOwnedEntity
{
    private readonly List<RoutineItem> _items;

    public string Name { get; private set; }
    public bool IsArchived { get; private set; }
    public IReadOnlyCollection<RoutineItem> Items => _items.AsReadOnly();

    private Routine(
        long id,
        long userId,
        string name,
        bool isArchived,
        List<RoutineItem> items) : base(id, userId)
    {
        Name = name;
        IsArchived = isArchived;
        _items = items;
    }

    public static Routine Create(long userId, string name)
    {
        var normalizedName = EnsureRequiredText(name, nameof(name), "Routine name is required.");
        return new Routine(0, userId, normalizedName, false, []);
    }

    public static Routine Reconstitute(
        long id,
        long userId,
        string name,
        bool isArchived,
        IEnumerable<RoutineItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var validId = EnsureValidPersistedId(id, nameof(id));
        var normalizedName = EnsureRequiredText(name, nameof(name), "Routine name is required.");
        return new Routine(validId, userId, normalizedName, isArchived, [.. items]);
    }

    public void Update(string name, bool isArchived, IEnumerable<RoutineItemDraft> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var drafts = items.ToList();
        ValidateUniqueOrders(drafts.Select(x => x.Order));
        ValidateUniqueExistingIds(drafts.Where(x => x.Id is > 0).Select(x => x.Id!.Value));

        var currentById = _items.Where(x => x.Id > 0).ToDictionary(x => x.Id);
        var nextItems = new List<RoutineItem>(drafts.Count);

        foreach (var draft in drafts)
        {
            if (draft.Id is > 0 && currentById.TryGetValue(draft.Id.Value, out var existing))
            {
                existing.Update(
                    draft.ExerciseId,
                    draft.Order,
                    draft.TargetSets,
                    draft.TargetWeightKg,
                    draft.TargetReps,
                    draft.TargetDurationSeconds);
                nextItems.Add(existing);
            }
            else
            {
                nextItems.Add(RoutineItem.Create(
                    draft.ExerciseId,
                    draft.Order,
                    draft.TargetSets,
                    draft.TargetWeightKg,
                    draft.TargetReps,
                    draft.TargetDurationSeconds));
            }
        }

        var normalizedName = EnsureRequiredText(name, nameof(name), "Routine name is required.");
        Name = normalizedName;
        IsArchived = isArchived;
        _items.Clear();
        _items.AddRange(nextItems);
    }

    public void Archive() => IsArchived = true;
    public void Unarchive() => IsArchived = false;

    private static void ValidateUniqueOrders(IEnumerable<int> orders)
    {
        var list = orders.ToList();
        if (list.Any(o => o <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(orders), "Item order must be greater than zero.");
        }

        if (list.Distinct().Count() != list.Count)
        {
            throw new InvalidOperationException("Duplicate item order values are not allowed within a routine.");
        }
    }

    private static void ValidateUniqueExistingIds(IEnumerable<long> ids)
    {
        var list = ids.ToList();
        if (list.Distinct().Count() != list.Count)
        {
            throw new InvalidOperationException("Duplicate routine item IDs are not allowed in a routine update.");
        }
    }
}

public sealed record RoutineItemDraft(
    long? Id,
    long ExerciseId,
    int Order,
    int TargetSets,
    decimal? TargetWeightKg = null,
    int? TargetReps = null,
    int? TargetDurationSeconds = null);