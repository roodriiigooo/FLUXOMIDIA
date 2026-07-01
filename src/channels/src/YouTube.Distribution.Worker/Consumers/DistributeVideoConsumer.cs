using MassTransit;
using ProcessingJob.Application.Ports.Driven;
using Shared.Messages;
using System;
using System.Linq;
using System.Threading.Tasks;
using Common.Domain.Enums;
using YouTube.Distribution.Worker.Adapter;
using MediaAsset.Domain;

namespace YouTube.Distribution.Worker.Consumers;

public class DistributeVideoConsumer : IConsumer<DistributionReadyEvent>
{
    private readonly ILogger<DistributeVideoConsumer> _logger;
    private readonly YouTubeAdapter _youTubeAdapter;
    private readonly IProcessingJobRepository _jobRepository;

    public DistributeVideoConsumer(
        ILogger<DistributeVideoConsumer> logger,
        YouTubeAdapter youTubeAdapter,
        IProcessingJobRepository jobRepository)
    {
        _logger = logger;
        _youTubeAdapter = youTubeAdapter;
        _jobRepository = jobRepository;
    }

    public async Task Consume(ConsumeContext<DistributionReadyEvent> context)
    {
        var message = context.Message;

        // A LÓGICA DE DECISÃO: O worker só age se seu canal estiver na lista.
        if (!message.DesiredChannels.Contains(Channel.YouTube.ToString(), StringComparer.OrdinalIgnoreCase))
        {
            _logger.LogInformation("[YOUTUBE] Ignorando JobId {JobId}: Canal YouTube não foi selecionado na criação do Job.", message.JobId);
            return;
        }

        _logger.LogInformation(">>> [YOUTUBE] Recebido SINAL VERDE do Orquestrador para distribuir o JobId: {JobId}", message.JobId);

        var job = await _jobRepository.GetByMediaAssetIdAsync(message.AssetId);
        if (job is null)
        {
            _logger.LogError("[YOUTUBE] ERRO CRÍTICO: ProcessingJob com AssetId {AssetId} não foi encontrado.", message.AssetId);
            return;
        }

        // Em um cenário real, buscaríamos o MediaAsset para obter o nome do arquivo original.
        // E buscaríamos na lista de Tasks do Job o caminho para o vídeo transcodificado.
        var videoTask = job.Tasks.FirstOrDefault(t => t.TaskType == "VideoTranscode_1080p");
        if (videoTask is null)
        {
            _logger.LogError("[YOUTUBE] ERRO CRÍTICO: Tarefa de transcodificação de vídeo não encontrada no Job. JobId: {JobId}", message.JobId);
            return;
        }

        var asset = new MediaAsset.Domain.MediaAsset(message.UserId, "dummy-filename.mp4", videoTask.ResultFilePath);

        await _youTubeAdapter.DistributeAsync(asset, job);

        job.AddCompletedTask("Distribution_YouTube_Success", $"https://youtube.com/watch?v={Guid.NewGuid().ToString().Substring(0, 11)}");
        await _jobRepository.UpdateAsync(job);

        _logger.LogInformation("<<< [YOUTUBE] Processo de distribuição concluído e Job atualizado. JobId: {JobId}", message.JobId);
    }
}