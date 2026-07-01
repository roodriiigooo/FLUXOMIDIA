using System;
using System.Collections.Generic;

namespace Shared.Messages;

public record DistributionReadyEvent
{
    public required Guid JobId { get; init; }
    public required Guid AssetId { get; init; }
    public required Guid UserId { get; init; }
    public required List<string> DesiredChannels { get; init; }
}