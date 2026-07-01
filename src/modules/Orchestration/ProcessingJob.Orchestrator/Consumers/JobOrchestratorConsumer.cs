using MassTransit;
using ProcessingJob.Application.Ports.Driven;
using ProcessingJob.Domain;
using Shared.Messages;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProcessingJob.Orchestrator.Consumers;

public class JobOrchestratorConsumer :
    IConsumer<NewMediaAssetReceivedEvent>,
    IConsumer<ProcessingTaskCompletedEvent>
{
    private readonly ILogger<JobOrchestratorConsumer> _logger;
    private readonly IProcessingJobRepository _jobRepository;
    private readonly IBus _bus;

    public JobOrchestratorConsumer(ILogger<JobOrchestratorConsumer> logger, IProcessingJobRepository jobRepository, IBus bus)
    {
        _logger = logger;
        _jobRepository = jobRepository;
        _bus = bus;
    }

    public async Task Consume(ConsumeContext<NewMediaAssetReceivedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("ORQUESTRADOR: Recebido evento de nova mídia. AssetId: {AssetId}", message.AssetId);

        var existingJob = await _jobRepository.GetByMediaAssetIdAsync(message.AssetId);
        if (existingJob is not null)
        {
            _logger.LogWarning("ORQUESTRADOR: Um ProcessingJob para o AssetId {AssetId} já existe. Ignorando.", message.AssetId);
            return;
        }

        var newJob = new Domain.ProcessingJob(message.AssetId, message.DesiredChannels);
        await _jobRepository.AddAsync(newJob);
        _logger.LogInformation("ORQUESTRADOR: ProcessingJob criado com Id: {JobId}", newJob.Id);

        var startedEvent = new ProcessingStartedEvent
        {
            AssetId = message.AssetId,
            JobId = newJob.Id,
            UserId = message.UserId, // Propagando o novo UserId
            OriginalFileName = message.OriginalFileName,
            StoragePath = message.StoragePath
        };
        await _bus.Publish(startedEvent);
        _logger.LogInformation("ORQUESTRADOR: Evento ProcessingStarted publicado. JobId: {JobId}", newJob.Id);
    }

    public async Task Consume(ConsumeContext<ProcessingTaskCompletedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("ORQUESTRADOR: Recebida conclusão de tarefa '{TaskType}' para o JobId: {JobId}", message.CompletedTask.TaskType, message.JobId);

        var job = await _jobRepository.GetByMediaAssetIdAsync(message.AssetId);
        if (job is null)
        {
            _logger.LogError("ORQUESTRADOR: ERRO CRÍTICO: Job não encontrado para a conclusão da tarefa. JobId: {JobId}", message.JobId);
            return;
        }

        job.AddCompletedTask(message.CompletedTask.TaskType, message.CompletedTask.ResultFilePath);
        await _jobRepository.UpdateAsync(job);
        _logger.LogInformation("ORQUESTRADOR: Job atualizado com a nova tarefa. JobId: {JobId}", message.JobId);

        CheckIfJobIsReadyForDistribution(job, context.Message.UserId);
    }

    private void CheckIfJobIsReadyForDistribution(Domain.ProcessingJob job, Guid userId)
    {
        var hasVideo = job.Tasks.Any(t => t.TaskType.StartsWith("VideoTranscode"));
        var hasAudio = job.Tasks.Any(t => t.TaskType.StartsWith("AudioExtraction"));
        var hasSubtitle = job.Tasks.Any(t => t.TaskType.StartsWith("SubtitleGeneration"));

        if (hasVideo && hasAudio && hasSubtitle)
        {
            _logger.LogInformation("ORQUESTRADOR: CONDIÇÕES ATINGIDAS! Todas as tarefas de base concluídas para o JobId: {JobId}", job.Id);

            var distributionReadyEvent = new DistributionReadyEvent
            {
                JobId = job.Id,
                AssetId = job.MediaAssetId,
                UserId = userId,
                DesiredChannels = job.DesiredDistributionChannels
            };

            _bus.Publish(distributionReadyEvent);
            _logger.LogInformation("ORQUESTRADOR: Evento DistributionReady publicado para o JobId: {JobId}", job.Id);
        }
    }
}