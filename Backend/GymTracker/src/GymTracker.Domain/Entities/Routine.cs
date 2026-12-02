using System;
using System.Collections.Generic;
using System.Linq;

namespace GymTracker.Domain.Entities;

public sealed class Routine
{
    private readonly List<RoutineItem> _items;

    public long Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsArchived { get; private set; }
    public IReadOnlyCollection<RoutineItem> Items => _items.AsReadOnly();

    private Routine(long id, string name, bool isArchived, List<RoutineItem> items)
    {
        Id = id;
        Name = name;
        IsArchived = isArchived;
        _items = items;
    }

    public static Routine Create(string name)
    {
        return new Routine(0, ValidateAndNormalizeName(name), false, []);
    }

    public static Routine Reconstitute(
        long id,
        string name,
        bool isArchived,
        IEnumerable<RoutineItem> items)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        return new Routine(id, ValidateAndNormalizeName(name), isArchived, [.. items]);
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

        Name = ValidateAndNormalizeName(name);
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

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Routine name is required.", nameof(name));
        }

        return name.Trim();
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