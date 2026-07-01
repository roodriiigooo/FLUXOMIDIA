using System;
using System.Collections.Generic;

namespace Shared.Contracts;

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AssetDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<string> DesiredDistributionChannels { get; set; } = new();

    // NOVO: Adiciona a lista de tarefas/sub-assets
    public List<ProcessingTaskDto> Tasks { get; set; } = new();
}