using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProcessingJob.Application.Ports.Driven;

namespace Shared.Infrastructure.Persistence.Postgres.Repositories;

public class ProcessingJobRepository : IProcessingJobRepository
{
    private readonly FluxoMidiaDbContext _context;
    private readonly ILogger<ProcessingJobRepository> _logger;

    public ProcessingJobRepository(FluxoMidiaDbContext context, ILogger<ProcessingJobRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(ProcessingJob.Domain.ProcessingJob job)
    {
        await _context.ProcessingJobs.AddAsync(job);
        await _context.SaveChangesAsync();
    }

    public async Task<ProcessingJob.Domain.ProcessingJob?> GetByMediaAssetIdAsync(Guid mediaAssetId)
    {
        // IMPORTANTE: Removemos o .AsNoTracking().
        // Isso é crucial para que o DbContext "observe" (track) a entidade que retornamos.
        // Qualquer mudança feita nela será detectada pelo SaveChangesAsync.
        return await _context.ProcessingJobs.FirstOrDefaultAsync(j => j.MediaAssetId == mediaAssetId);
    }

    public async Task UpdateAsync(ProcessingJob.Domain.ProcessingJob job)
    {
        // Como a entidade 'job' já está sendo observada pelo DbContext (porque a buscamos sem AsNoTracking),
        // nós não precisamos chamar _context.ProcessingJobs.Update(job).
        // O EF Core já sabe que ela foi modificada quando chamamos job.AddCompletedTask(...).
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning("DbUpdateConcurrencyException para o JobId {JobId}. O erro será relançado para que o MassTransit possa fazer a retentativa.", job.Id);
            // Relançamos a exceção. O MassTransit irá capturá-la.
            throw;
        }
    }
}