
namespace KanbanLite.SharedKernel.Entity;

public abstract class EntityBase
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }

    protected EntityBase(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
    }
    protected EntityBase() { }

    public override bool Equals(object? obj) =>
    obj is EntityBase other && GetType() == other.GetType() && Id == other.Id;

    public override int GetHashCode() => Id.GetHashCode();
}
