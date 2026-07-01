using ProcessingJob.Domain;
using System;

namespace Shared.Messages;

public record ProcessingTaskCompletedEvent
{
    public required Guid JobId { get; init; }
    public required Guid AssetId { get; init; }
    public required Guid UserId { get; init; }
    public required ProcessingTask CompletedTask { get; init; }
}