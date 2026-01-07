using System.Dynamic;
using Entities.DataTransferObjects;
using Entities.RequestFeatures;
using Entities.ResultModel;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Services.Abstract
{
    public interface IJobService
    {
        Task<Result<IEnumerable<JobDto>>> GetAllJobsAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<JobDto>> GetOneJobByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<(IEnumerable<ExpandoObject> jobs, MetaData metaData)>> GetJobsByParametersAsync(JobParameters jobParameters, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<JobDto>> CreateJobAsync(JobDtoForCreate jobDto, CancellationToken cancellationToken = default);
        Task<Result<JobDtoForUpdate>> UpdateJobAsync(JobDtoForUpdate jobDto, int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteJobAsync(int id, CancellationToken cancellationToken = default);
    }
}
