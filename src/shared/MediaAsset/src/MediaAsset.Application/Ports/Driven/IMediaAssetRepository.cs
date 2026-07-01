using MediaAsset.Domain;

namespace MediaAsset.Application.Ports.Driven;

// Contrato para persistência de MediaAssets.
// A implementação real (com PostgreSQL) será feita em outra camada (Infraestrutura).
public interface IMediaAssetRepository
{
    Task AddAsync(Domain.MediaAsset mediaAsset);
    Task<Domain.MediaAsset?> GetByIdAsync(Guid id);
}