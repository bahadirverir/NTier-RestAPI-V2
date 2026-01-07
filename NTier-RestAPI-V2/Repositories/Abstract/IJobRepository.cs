using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Abstract
{ 
    public interface IJobRepository : IGenericRepository<Job>
    {
        Task<PagedList<Job>> GetJobsByParametersAsync(JobParameters jobParameters, bool trackChanges, CancellationToken cancellationToken = default);
    }
}