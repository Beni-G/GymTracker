namespace GymTracker.Infrastructure.Persistence.Entities.BaseTypes;

public abstract class UserOwnedDbEntity : DbEntity
{
    public long UserId { get; set; }
}
