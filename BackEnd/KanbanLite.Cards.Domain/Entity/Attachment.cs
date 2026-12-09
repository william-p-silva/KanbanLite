
using KanbanLite.SharedKernel.Entity;

namespace KanbanLite.Cards.Domain.Entity;

public class Attachment : EntityBase
{
    public Guid CardId { get; private set; }
    public Guid UploadedByBoardMemberId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public decimal SizeBytes { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal Attachment() { }

    private Attachment(
        Guid id,
        Guid cardId,
        Guid uploadedByBoardMemberId,
        string fileName,
        string contentType,
        string storageKey,
        decimal sizeBytes) : base(id)
    {
        CardId = cardId;
        UploadedByBoardMemberId = uploadedByBoardMemberId;
        FileName = fileName;
        ContentType = contentType;
        StorageKey = storageKey;
        SizeBytes = sizeBytes;
    }
}
