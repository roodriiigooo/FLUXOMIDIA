using System;

namespace Shared.Messages;

public record ProcessingStartedEvent
{
    public required Guid AssetId { get; init; }
    public required Guid JobId { get; init; }
    public required Guid UserId { get; init; }
    public required string OriginalFileName { get; init; }
    public required string StoragePath { get; init; }
}