using Common.Domain.Enums; // Supondo que o Enum Channel esteja em um projeto comum
using MediaAsset.Domain;
using ProcessingJob.Domain;

namespace ProcessingJob.Application.Ports.Driven;

// Contrato que TODOS os nossos adapters de canal (YouTube, Spotify, etc.) devem seguir.
public interface IDistributionAdapter
{
    // Identifica para qual canal este adapter serve
    Channel Channel { get; }

    // O método que executa a distribuição
    Task DistributeAsync(MediaAsset.Domain.MediaAsset asset, ProcessingJob.Domain.ProcessingJob job);
}