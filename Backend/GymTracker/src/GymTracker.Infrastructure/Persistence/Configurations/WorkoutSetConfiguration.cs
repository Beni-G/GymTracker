using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Infrastructure.Persistence.Configurations;

public sealed class WorkoutSetConfiguration : IEntityTypeConfiguration<WorkoutSetEntity>
{
    public void Configure(EntityTypeBuilder<WorkoutSetEntity> builder)
    {
        builder.ToTable("workout_sets");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(x => x.WorkoutSessionId)
            .HasColumnName("workout_session_id")
            .IsRequired();

        builder.Property(x => x.ExerciseId)
            .HasColumnName("exercise_id")
            .IsRequired();

        builder.Property(x => x.SetNumber)
            .HasColumnName("set_number")
            .IsRequired();

        builder.Property(x => x.WeightKg)
            .HasColumnName("weight_kg")
            .HasPrecision(6, 2);

        builder.Property(x => x.Reps)
            .HasColumnName("reps");

        builder.Property(x => x.DurationSeconds)
            .HasColumnName("duration_seconds");

        builder.Property(x => x.Notes)
            .HasColumnName("notes")
            .HasMaxLength(1000);

        builder.HasOne<ExerciseEntity>()
            .WithMany()
            .HasForeignKey(x => x.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_workout_sets_exercises_exercise_id");

        builder.HasIndex(x => new { x.WorkoutSessionId, x.SetNumber })
            .HasDatabaseName("ix_workout_sets_workout_session_id_set_number");

        builder.HasIndex(x => x.ExerciseId)
            .HasDatabaseName("ix_workout_sets_exercise_id");
    }
}