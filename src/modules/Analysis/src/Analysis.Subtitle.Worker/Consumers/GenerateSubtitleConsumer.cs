using MassTransit;
using ProcessingJob.Domain;
using Shared.Messages;
using System;
using System.Threading.Tasks;

namespace Analysis.Subtitle.Worker.Consumers;

public class GenerateSubtitleConsumer : IConsumer<ProcessingStartedEvent>
{
    private readonly ILogger<GenerateSubtitleConsumer> _logger;
    private readonly IBus _bus;

    public GenerateSubtitleConsumer(ILogger<GenerateSubtitleConsumer> logger, IBus bus)
    {
        _logger = logger;
        _bus = bus;
    }

    public async Task Consume(ConsumeContext<ProcessingStartedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation(">>> [LEGENDA] Processamento iniciado para o JobId: {JobId}", message.JobId);

        _logger.LogInformation("[LEGENDA] Enviando áudio para serviço de IA...");
        await Task.Delay(8000);

        var resultFilePath = $"{message.StoragePath}_pt-br.srt";

        _logger.LogInformation("<<< [LEGENDA] Geração de legenda concluída. JobId: {JobId}", message.JobId);

        var taskCompletedEvent = new ProcessingTaskCompletedEvent
        {
            JobId = message.JobId,
            AssetId = message.AssetId,
            UserId = message.UserId, // Propaga o UserId
            CompletedTask = new ProcessingTask("SubtitleGeneration_SRT", resultFilePath, ProcessingJob.Domain.TaskStatus.Completed, null)
        };
        await _bus.Publish(taskCompletedEvent);
        _logger.LogInformation("[LEGENDA] Evento ProcessingTaskCompletedEvent publicado para o JobId: {JobId}", message.JobId);
    }
}