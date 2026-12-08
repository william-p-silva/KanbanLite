
namespace KanbanLite.SharedKernel.Eventes;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredAtUtc { get; }
}
