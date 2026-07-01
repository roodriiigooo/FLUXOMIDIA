using MassTransit;
using ProcessingJob.Application.Ports.Driven;
using Shared.Messages;
using Spotify.Podcast.Worker.Adapter;
using System;
using System.Linq;
using System.Threading.Tasks;
using Common.Domain.Enums;

namespace Spotify.Podcast.Worker.Consumers;

public class DistributeAudioConsumer : IConsumer<DistributionReadyEvent>
{
    private readonly ILogger<DistributeAudioConsumer> _logger;
    private readonly SpotifyAdapter _spotifyAdapter;
    private readonly IProcessingJobRepository _jobRepository;

    public DistributeAudioConsumer(
        ILogger<DistributeAudioConsumer> logger,
        SpotifyAdapter spotifyAdapter,
        IProcessingJobRepository jobRepository)
    {
        _logger = logger;
        _spotifyAdapter = spotifyAdapter;
        _jobRepository = jobRepository;
    }

    public async Task Consume(ConsumeContext<DistributionReadyEvent> context)
    {
        var message = context.Message;

        if (!message.DesiredChannels.Contains(Channel.Spotify.ToString(), StringComparer.OrdinalIgnoreCase))
        {
            _logger.LogInformation("[SPOTIFY] Ignorando JobId {JobId}: Canal Spotify não foi selecionado na criação do Job.", message.JobId);
            return;
        }

        _logger.LogInformation(">>> [SPOTIFY] Recebido SINAL VERDE do Orquestrador para distribuir o JobId: {JobId}", message.JobId);

        var job = await _jobRepository.GetByMediaAssetIdAsync(message.AssetId);
        if (job is null)
        {
            _logger.LogError("[SPOTIFY] ERRO CRÍTICO: ProcessingJob com AssetId {AssetId} não foi encontrado.", message.AssetId);
            return;
        }

        var audioTask = job.Tasks.FirstOrDefault(t => t.TaskType == "AudioExtraction_MP3");
        if (audioTask is null)
        {
            _logger.LogError("[SPOTIFY] ERRO CRÍTICO: Tarefa de extração de áudio não encontrada no Job. JobId: {JobId}", message.JobId);
            return;
        }

        var asset = new MediaAsset.Domain.MediaAsset(message.UserId, "dummy-audio.mp3", audioTask.ResultFilePath);

        await _spotifyAdapter.DistributeAsync(asset, job);

        job.AddCompletedTask("Distribution_Spotify_Success", $"https://open.spotify.com/episode/{Guid.NewGuid()}");
        await _jobRepository.UpdateAsync(job);

        _logger.LogInformation("<<< [SPOTIFY] Processo de distribuição concluído e Job atualizado. JobId: {JobId}", message.JobId);
    }
}