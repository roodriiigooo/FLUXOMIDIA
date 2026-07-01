using MassTransit;
using ProcessingJob.Domain;
using Shared.Messages;
using System;
using System.Threading.Tasks;

namespace Transcoding.Video.Worker.Consumers;

public class TranscodeVideoConsumer : IConsumer<ProcessingStartedEvent>
{
    private readonly ILogger<TranscodeVideoConsumer> _logger;
    private readonly IBus _bus;

    public TranscodeVideoConsumer(ILogger<TranscodeVideoConsumer> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;
    }

    public async Task Consume(ConsumeContext<ProcessingStartedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation(">>> [VÍDEO] Processamento iniciado para o JobId: {JobId}", message.JobId);

        _logger.LogInformation("[VÍDEO] Iniciando transcodificação do arquivo: {FileName}", message.OriginalFileName);
        await Task.Delay(5000);

        var resultFilePath = $"{message.StoragePath}_1080p.mp4";

        _logger.LogInformation("<<< [VÍDEO] Transcodificação concluída. JobId: {JobId}", message.JobId);

        var taskCompletedEvent = new ProcessingTaskCompletedEvent
        {
            JobId = message.JobId,
            AssetId = message.AssetId,
            UserId = message.UserId, // Propaga o UserId
            CompletedTask = new ProcessingTask("VideoTranscode_1080p", resultFilePath, ProcessingJob.Domain.TaskStatus.Completed, null)
        };
        await _bus.Publish(taskCompletedEvent);
        _logger.LogInformation("[VÍDEO] Evento ProcessingTaskCompletedEvent publicado para o JobId: {JobId}", message.JobId);
    }
}