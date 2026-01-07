using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstract;
using Repositories.RepositoryExtensions;

namespace Repositories.Concrete
{ 
    public class JobRepository : GenericRepository<Job>, IJobRepository
    {
        public JobRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PagedList<Job>> GetJobsByParametersAsync(JobParameters jobParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var jobs = trackChanges
                ? _context.Jobs
                : _context.Jobs.AsNoTracking();

            jobs = jobs
                .FilterJobs(jobParameters)
                .Search(jobParameters.JobTitle)
                .Sort(jobParameters.OrderBy);  
            
            return await PagedList<Job>.ToPagedListAsync(
                jobs,
                jobParameters.PageNumber,
                jobParameters.PageSize,
                cancellationToken);
        }
    }
}