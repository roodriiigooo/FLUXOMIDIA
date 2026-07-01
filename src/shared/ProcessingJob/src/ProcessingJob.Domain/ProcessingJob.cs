using System;
using System.Collections.Generic;

namespace ProcessingJob.Domain;

public class ProcessingJob
{
    public Guid Id { get; private set; }
    public Guid MediaAssetId { get; private set; }
    public JobStatus Status { get; private set; }
    public uint Version { get; private set; }

    // NOVO: Armazena os canais de distribuição que o usuário selecionou.
    public List<string> DesiredDistributionChannels { get; private set; }

    private readonly List<ProcessingTask> _tasks = new();
    public IReadOnlyCollection<ProcessingTask> Tasks => _tasks.AsReadOnly();

    protected ProcessingJob() { }

    public ProcessingJob(Guid mediaAssetId, List<string> desiredChannels)
    {
        Id = Guid.NewGuid();
        MediaAssetId = mediaAssetId;
        Status = JobStatus.Started;
        DesiredDistributionChannels = desiredChannels ?? new List<string>();
    }

    public void AddCompletedTask(string taskType, string resultFilePath)
    {
        var task = new ProcessingTask(taskType, resultFilePath, TaskStatus.Completed, null);
        _tasks.Add(task);
    }

    public void AddFailedTask(string taskType, string errorMessage)
    {
        var task = new ProcessingTask(taskType, string.Empty, TaskStatus.Failed, errorMessage);
        _tasks.Add(task);
    }

    public void MarkAsFailed()
    {
        Status = JobStatus.Failed;
    }
}

public record ProcessingTask(
    string TaskType,
    string ResultFilePath,
    TaskStatus Status,
    string? ErrorMessage);

public enum JobStatus { Started, Completed, Failed }
public enum TaskStatus { Completed, Failed }