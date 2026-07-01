using ProcessingJob.Domain;

namespace ProcessingJob.Application.Ports.Driven;

public interface IProcessingJobRepository
{
    Task AddAsync(Domain.ProcessingJob job);
    Task UpdateAsync(Domain.ProcessingJob job);
    Task<Domain.ProcessingJob?> GetByMediaAssetIdAsync(Guid mediaAssetId);
}