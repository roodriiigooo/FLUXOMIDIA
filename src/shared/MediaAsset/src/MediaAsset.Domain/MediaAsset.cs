using System;

namespace MediaAsset.Domain;

public class MediaAsset
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; } // DE: string StoreId, PARA: Guid UserId
    public string OriginalFileName { get; private set; }
    public string StoragePath { get; private set; }
    public AssetStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected MediaAsset() { }

    public MediaAsset(Guid userId, string originalFileName, string storagePath)
    {
        Id = Guid.NewGuid();
        UserId = userId; // Construtor atualizado
        OriginalFileName = originalFileName;
        StoragePath = storagePath;
        Status = AssetStatus.Ingested;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsProcessing() => Status = AssetStatus.Processing;
    public void MarkAsCompleted() => Status = AssetStatus.Completed;
    public void MarkAsFailed() => Status = AssetStatus.Failed;
}

public enum AssetStatus
{
    Ingested,
    Processing,
    Completed,
    Failed
}