using System;
using System.Collections.Generic;

namespace Shared.Contracts;

public enum TaskStatusDto
{
    Completed = 0,
    Failed = 1,
    Pending = 2
}

public record ProcessingTaskDto(
    string TaskType,
    string ResultFilePath,
    TaskStatusDto Status,
    string? ErrorMessage);

public class JobStatusDto
{
    public Guid JobId { get; set; }
    public Guid AssetId { get; set; }
    public string Status { get; set; } = "";
    public Guid UserId { get; set; }
    public string Username { get; set; } = "";
    public List<ProcessingTaskDto> Tasks { get; set; } = new();
    public List<string> DesiredDistributionChannels { get; set; } = new();
}