

namespace KanbanLite.SharedKernel.Abstractions.Security;

public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsAuthenticated { get; }
}
