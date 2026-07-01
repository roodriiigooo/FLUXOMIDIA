using System;
using System.Collections.Generic;

namespace Shared.Messages;

public record NewMediaAssetReceivedEvent
{
    public required Guid AssetId { get; init; }
    public required Guid UserId { get; init; }
    public required string OriginalFileName { get; init; }
    public required string StoragePath { get; init; }
    public required List<string> DesiredChannels { get; init; }
}