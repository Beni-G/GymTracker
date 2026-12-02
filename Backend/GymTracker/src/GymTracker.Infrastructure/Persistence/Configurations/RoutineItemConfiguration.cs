using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Infrastructure.Persistence.Configurations;

public sealed class RoutineItemConfiguration : IEntityTypeConfiguration<RoutineItemEntity>
{
    public void Configure(EntityTypeBuilder<RoutineItemEntity> builder)
    {
        builder.ToTable("routine_items");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(x => x.RoutineId)
            .HasColumnName("routine_id")
            .IsRequired();

        builder.Property(x => x.ExerciseId)
            .HasColumnName("exercise_id")
            .IsRequired();

        builder.Property(x => x.Order)
            .HasColumnName("sort_order")
            .IsRequired();

        builder.Property(x => x.TargetSets)
            .HasColumnName("target_sets")
            .IsRequired();

        builder.Property(x => x.TargetWeightKg)
            .HasColumnName("target_weight_kg")
            .HasPrecision(6, 2);

        builder.Property(x => x.TargetReps)
            .HasColumnName("target_reps");

        builder.Property(x => x.TargetDurationSeconds)
            .HasColumnName("target_duration_seconds");

        builder.HasOne<ExerciseEntity>()
            .WithMany()
            .HasForeignKey(x => x.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_routine_items_exercises_exercise_id");

        builder.HasIndex(x => new { x.RoutineId, x.Order })
            .HasDatabaseName("ix_routine_items_routine_id_sort_order");

        builder.HasIndex(x => x.ExerciseId)
            .HasDatabaseName("ix_routine_items_exercise_id");
    }
}