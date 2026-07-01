using MassTransit;
using ProcessingJob.Domain;
using Shared.Messages;
using System;
using System.Threading.Tasks;
using TaskStatus = ProcessingJob.Domain.TaskStatus;

namespace Transcoding.Audio.Worker.Consumers;

public class ProcessAudioConsumer : IConsumer<ProcessingStartedEvent>
{
    private readonly ILogger<ProcessAudioConsumer> _logger;
    private readonly IBus _bus;

    public ProcessAudioConsumer(ILogger<ProcessAudioConsumer> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;
    }

    public async Task Consume(ConsumeContext<ProcessingStartedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation(">>> [ÁUDIO] Processamento iniciado para o JobId: {JobId}", message.JobId);

        _logger.LogInformation("[ÁUDIO] Iniciando extração de áudio do arquivo: {FileName}", message.OriginalFileName);
        await Task.Delay(2000);

        var resultFilePath = $"{message.StoragePath}_audio.mp3";

        _logger.LogInformation("<<< [ÁUDIO] Extração de áudio concluída. JobId: {JobId}", message.JobId);

        var taskCompletedEvent = new ProcessingTaskCompletedEvent
        {
            JobId = message.JobId,
            AssetId = message.AssetId,
            UserId = message.UserId, // Propaga o UserId
            CompletedTask = new ProcessingTask("AudioExtraction_MP3", resultFilePath, TaskStatus.Completed, null)
        };
        await _bus.Publish(taskCompletedEvent);
        _logger.LogInformation("[ÁUDIO] Evento ProcessingTaskCompletedEvent publicado para o JobId: {JobId}", message.JobId);
    }
}