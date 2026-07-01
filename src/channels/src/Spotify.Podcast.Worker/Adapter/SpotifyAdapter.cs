using Common.Domain.Enums;
using ProcessingJob.Application.Ports.Driven;

namespace Spotify.Podcast.Worker.Adapter;

public class SpotifyAdapter : IDistributionAdapter
{
    private readonly ILogger<SpotifyAdapter> _logger;
    public Channel Channel => Channel.Spotify;

    public SpotifyAdapter(ILogger<SpotifyAdapter> logger)
    {
        _logger = logger;
    }

    public async Task DistributeAsync(MediaAsset.Domain.MediaAsset asset, ProcessingJob.Domain.ProcessingJob job)
    {
        _logger.LogInformation("--- Iniciando distribuição para o Spotify ---");
        _logger.LogInformation("Canal: {Channel}, AssetId: {AssetId}", Channel, asset.Id);

        // LÓGICA SIMULADA:
        _logger.LogInformation("1. Conectando à API do Spotify for Podcasters com as credenciais do UserId: {StoreId}", asset.UserId);
        await Task.Delay(1000);
        _logger.LogInformation("2. Fazendo upload do arquivo de áudio: {FilePath}", asset.StoragePath);
        await Task.Delay(2000);
        _logger.LogInformation("3. Publicando novo episódio com metadados...");
        await Task.Delay(1000);
        _logger.LogInformation("--- Distribuição para o Spotify CONCLUÍDA com sucesso! ---");
    }
}