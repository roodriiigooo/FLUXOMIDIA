using Common.Domain.Enums;
using ProcessingJob.Application.Ports.Driven;

namespace YouTube.Distribution.Worker.Adapter;

public class YouTubeAdapter : IDistributionAdapter
{
    private readonly ILogger<YouTubeAdapter> _logger;
    public Channel Channel => Channel.YouTube;

    public YouTubeAdapter(ILogger<YouTubeAdapter> logger)
    {
        _logger = logger;
    }

    public async Task DistributeAsync(MediaAsset.Domain.MediaAsset asset, ProcessingJob.Domain.ProcessingJob job)
    {
        _logger.LogInformation("--- Iniciando distribuição para o YouTube ---");
        _logger.LogInformation("Canal: {Channel}, AssetId: {AssetId}", Channel, asset.Id);

        // LÓGICA SIMULADA: Em um cenário real, aqui entraria o código para
        // usar a biblioteca de cliente do Google para se autenticar e fazer o upload.
        _logger.LogInformation("1. Conectando à API do YouTube com as credenciais do UserId: {UserId}", asset.UserId);
        await Task.Delay(1000);
        _logger.LogInformation("2. Fazendo upload do arquivo de vídeo: {FilePath}", asset.StoragePath);
        await Task.Delay(4000);
        _logger.LogInformation("3. Enviando metadados (título, descrição, legendas)...");
        await Task.Delay(1000);
        _logger.LogInformation("--- Distribuição para o YouTube CONCLUÍDA com sucesso! ---");
    }
}