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

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.IsArchived)
            .HasColumnName("is_archived")
            .IsRequired();

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.RoutineId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_routine_items_routines_routine_id");

        builder.HasIndex(x => x.IsArchived)
            .HasDatabaseName("ix_routines_is_archived");
    }
}
