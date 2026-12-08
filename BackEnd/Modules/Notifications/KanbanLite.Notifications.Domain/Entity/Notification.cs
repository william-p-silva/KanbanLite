

using KanbanLite.Notifications.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Notifications.Domain.Entity;

public class Notification
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Payload { get; private set; } = string.Empty;
    public NotificationType Type { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    internal Notification() { }

    public Notification(string payload, NotificationType type, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(payload))
            throw new InvalidStateException("Payload cannot be null or empty.", nameof(payload));

        if(userId == Guid.Empty)
            throw new InvalidStateException("UserId cannot be empty.", nameof(userId));

        Id = Guid.NewGuid();
        UserId = userId;
        Payload = payload;
        Type = type;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        if (ReadAt.HasValue)
            throw new InvalidStateException("Notification is already marked as read.");
        ReadAt = DateTime.UtcNow;
    }
}
