using MassTransit;
using ProcessingJob.Application.Ports.Driven;
using Shared.Messages;

namespace ProcessingJob.Orchestrator.Consumers;

// Este consumidor é especial: ele escuta mensagens do tipo Fault<T>,
// que são publicadas pelo MassTransit quando um consumidor de T falha.
public class JobFaultConsumer : IConsumer<Fault<ProcessingStartedEvent>>
{
    private readonly ILogger<JobFaultConsumer> _logger;
    private readonly IProcessingJobRepository _jobRepository;

    public JobFaultConsumer(ILogger<JobFaultConsumer> logger, IProcessingJobRepository jobRepository)
    {
        _logger = logger;
        _jobRepository = jobRepository;
    }

    public async Task Consume(ConsumeContext<Fault<ProcessingStartedEvent>> context)
    {
        var fault = context.Message;
        var originalMessage = fault.Message; // A mensagem ProcessingStartedEvent que falhou
        var exception = fault.Exceptions.FirstOrDefault(); // A exceção que causou a falha

        _logger.LogError("--- ORQUESTRADOR DE FALHAS ATIVADO! ---");
        _logger.LogError("Uma falha ocorreu ao processar o JobId: {JobId}. Causa: {ConsumerType}",
            originalMessage.JobId, fault.Host.ProcessId);

        var job = await _jobRepository.GetByMediaAssetIdAsync(originalMessage.AssetId);
        if (job is null)
        {
            _logger.LogError("Job não encontrado para registrar a falha. JobId: {JobId}", originalMessage.JobId);
            return;
        }

        // Marca o Job inteiro como falho e adiciona uma tarefa de falha com a mensagem de erro.
        job.MarkAsFailed();
        job.AddFailedTask("ProcessingFailed", exception?.Message ?? "Erro desconhecido");

        await _jobRepository.UpdateAsync(job);

        _logger.LogInformation("Job {JobId} foi marcado como FALHO no banco de dados.", originalMessage.JobId);
    }
}