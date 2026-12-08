

using KanbanLite.SharedKernel.Eventes;

namespace KanbanLite.Organizations.Domain.Events;

public sealed record MemberAddedDomainEvent(Guid UserId, Guid OrganizationId) : DomainEvent;

