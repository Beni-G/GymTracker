using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Infrastructure.Persistence.Configurations;

public sealed class WorkoutSessionConfiguration : IEntityTypeConfiguration<WorkoutSessionEntity>
{
    public void Configure(EntityTypeBuilder<WorkoutSessionEntity> builder)
    {
        builder.ToTable("workout_sessions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(x => x.WorkoutDate)
            .HasColumnName("workout_date")
            .IsRequired();

        builder.Property(x => x.RoutineId)
            .HasColumnName("routine_id");

        builder.Property(x => x.Notes)
            .HasColumnName("notes")
            .HasMaxLength(2000);

        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_workout_sessions_users_user_id");

        builder.HasOne<RoutineEntity>()
            .WithMany()
            .HasForeignKey(x => x.RoutineId)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("fk_workout_sessions_routines_routine_id");

        builder.HasMany(x => x.Sets)
            .WithOne()
            .HasForeignKey(x => x.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_workout_sets_workout_sessions_workout_session_id");

        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("ix_workout_sessions_user_id");

        builder.HasIndex(x => x.WorkoutDate)
            .HasDatabaseName("ix_workout_sessions_workout_date");

        builder.HasIndex(x => x.RoutineId)
            .HasDatabaseName("ix_workout_sessions_routine_id");
    }
}