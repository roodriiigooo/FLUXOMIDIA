using MediaAsset.Application.Ports.Driven;
using MediaAsset.Domain;
using Microsoft.EntityFrameworkCore;

namespace Shared.Infrastructure.Persistence.Postgres.Repositories;

// Esta é a implementação CONCRETA do nosso contrato de repositório.
// É aqui que a "mágica" de salvar no banco acontece.
public class MediaAssetRepository : IMediaAssetRepository
{
    private readonly FluxoMidiaDbContext _context;

    public MediaAssetRepository(FluxoMidiaDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(MediaAsset.Domain.MediaAsset mediaAsset)
    {
        await _context.MediaAssets.AddAsync(mediaAsset);
        await _context.SaveChangesAsync();
    }

    public async Task<MediaAsset.Domain.MediaAsset?> GetByIdAsync(Guid id)
    {
        return await _context.MediaAssets.FirstOrDefaultAsync(x => x.Id == id);
    }
}