using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Infrastructure.Persistence.Configurations;

public sealed class RoutineConfiguration : IEntityTypeConfiguration<RoutineEntity>
{
    public void Configure(EntityTypeBuilder<RoutineEntity> builder)
    {
        builder.ToTable("routines");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.IsArchived)
            .HasColumnName("is_archived")
            .IsRequired();

        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_routines_users_user_id");

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.RoutineId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_routine_items_routines_routine_id");

        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("ix_routines_user_id");

        builder.HasIndex(x => x.IsArchived)
            .HasDatabaseName("ix_routines_is_archived");
    }
}