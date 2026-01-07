using System.Dynamic;
using AutoMapper;
using Entities.DataTransferObjects;
using Entities.ErrorModel;
using Entities.Models;
using Entities.RequestFeatures;
using Entities.ResultModel;
using Repositories.Abstract;
using Services.Abstract;

namespace Services.Concrete
{
    public class JobService : IJobService
    {
        private readonly IMapper _mapper;
        private readonly IDataShaper<JobDto> _shaper;
        private readonly IUnitOfWork _unitOfWork;

        public JobService(IUnitOfWork unitOfWork, IMapper mapper, IDataShaper<JobDto> shaper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _shaper = shaper;
        }

        // ---------------- GET ALL ----------------
        public async Task<Result<IEnumerable<JobDto>>> GetAllJobsAsync(bool trackChanges, CancellationToken cancellationToken = default)
        {
            var jobs = await _unitOfWork.Jobs.GetAllAsync(trackChanges, cancellationToken);
            return Result<IEnumerable<JobDto>>.Success(_mapper.Map<IEnumerable<JobDto>>(jobs));
        }

        // ---------------- GET ONE ----------------
        public async Task<Result<JobDto>> GetOneJobByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(id, trackChanges, cancellationToken);
            if (job == null)
                return Result<JobDto>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Job with id {id} not found"
                });

            return Result<JobDto>.Success(_mapper.Map<JobDto>(job));
        }

        // ---------------- GET WITH PARAMETERS ----------------
        public async Task<Result<(IEnumerable<ExpandoObject> jobs, MetaData metaData)>> GetJobsByParametersAsync(JobParameters jobParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var jobsWithMetaData = await _unitOfWork.Jobs.GetJobsByParametersAsync(jobParameters, trackChanges, cancellationToken);
            var jobsDto = _mapper.Map<IEnumerable<JobDto>>(jobsWithMetaData);
            var shapedData = _shaper.ShapeData(jobsDto, jobParameters.Fields);

            return Result<(IEnumerable<ExpandoObject>, MetaData)>.Success((shapedData, jobsWithMetaData.MetaData));
        }

        // ---------------- CREATE ----------------
        public async Task<Result<JobDto>> CreateJobAsync(JobDtoForCreate jobDto, CancellationToken cancellationToken = default)
        {
            // --- Business Kuralları: JobTitle çakışması ---
            var exists = await _unitOfWork.Jobs.ExistsAsync(
                j => j.JobTitle.ToLower() == jobDto.JobTitle.ToLower(), cancellationToken);

            if (exists)
            {
                return Result<JobDto>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = $"JobTitle '{jobDto.JobTitle}' already exists."
                });
            }
            
            // --- Department ID var mı? ---
            var departmentExists = await _unitOfWork.Departments
                .ExistsAsync(d => d.DepartmentID == jobDto.DepartmentID, cancellationToken);

            if (!departmentExists)
            {
                return Result<JobDto>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Department with ID '{jobDto.DepartmentID}' was not found."
                });
            }

            // --- Create ---
            var job = _mapper.Map<Job>(jobDto);
            var created = await _unitOfWork.Jobs.CreateAsync(job, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<JobDto>.Success(_mapper.Map<JobDto>(created));
        }

        // ---------------- UPDATE ----------------
        public async Task<Result<JobDtoForUpdate>> UpdateJobAsync(JobDtoForUpdate jobDto, int id, CancellationToken cancellationToken = default)
        {
            // 1️⃣ Önce ID kontrolü: Job var mı?
            var jobEntity = await _unitOfWork.Jobs.GetByIdAsync(id, true, cancellationToken);
            if (jobEntity == null)
                return Result<JobDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Job with id {id} not found"
                });

            // 2️⃣ JobTitle duplicate kontrolü (case-insensitive, id hariç)
            var exists = await _unitOfWork.Jobs.ExistsAsync(
                j => j.JobTitle.ToLower() == jobDto.JobTitle.ToLower() && j.JobID != id,
                cancellationToken);

            if (exists)
            {
                return Result<JobDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = $"Job With JobTitle '{jobDto.JobTitle}' already exists."
                });
            }

            // 3️⃣ Mapping ve update işlemi
            _mapper.Map(jobDto, jobEntity);
            _unitOfWork.Jobs.Update(jobEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 4️⃣ Başarılı dönüş
            return Result<JobDtoForUpdate>.Success(_mapper.Map<JobDtoForUpdate>(jobEntity));
        }

        // ---------------- DELETE ----------------
        public async Task<Result<bool>> DeleteJobAsync(int id, CancellationToken cancellationToken = default)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(id, false, cancellationToken);
            if (job == null)
                return Result<bool>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Job with id {id} not found"
                });

            _unitOfWork.Jobs.Delete(id);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
