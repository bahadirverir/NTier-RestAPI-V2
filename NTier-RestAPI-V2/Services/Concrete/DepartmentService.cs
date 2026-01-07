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
    public class DepartmentService : IDepartmentService
    {
        private readonly IMapper _mapper;
        private readonly IDataShaper<DepartmentDto> _shaper;
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper, IDataShaper<DepartmentDto> shaper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _shaper = shaper;
        }

        // ---------------- GET ALL ----------------
        public async Task<Result<IEnumerable<DepartmentDto>>> GetAllDepartmentsAsync(bool trackChanges, CancellationToken cancellationToken = default)
        {
            var departments = await _unitOfWork.Departments.GetAllAsync(trackChanges, cancellationToken);
            return Result<IEnumerable<DepartmentDto>>.Success(_mapper.Map<IEnumerable<DepartmentDto>>(departments));
        }

        // ---------------- GET ONE ----------------
        public async Task<Result<DepartmentDto>> GetOneDepartmentByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id, trackChanges, cancellationToken);
            if (department == null)
                return Result<DepartmentDto>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Department with id {id} not found"
                });

            return Result<DepartmentDto>.Success(_mapper.Map<DepartmentDto>(department));
        }

        // ---------------- GET WITH PARAMETERS ----------------
        public async Task<Result<(IEnumerable<ExpandoObject> departments, MetaData metaData)>> GetDepartmentsByParametersAsync(DepartmentParameters departmentParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var departmentsWithMetaData = await _unitOfWork.Departments.GetDepartmentsByParametersAsync(departmentParameters, trackChanges, cancellationToken);
            var departmentsDto = _mapper.Map<IEnumerable<DepartmentDto>>(departmentsWithMetaData);
            var shapedData = _shaper.ShapeData(departmentsDto, departmentParameters.Fields);

            return Result<(IEnumerable<ExpandoObject>, MetaData)>.Success((shapedData, departmentsWithMetaData.MetaData));
        }

        // ---------------- CREATE ----------------
        public async Task<Result<DepartmentDto>> CreateDepartmentAsync(DepartmentDtoForCreate departmentDto, CancellationToken cancellationToken = default)
        {
            // --- Business Kuralları: DepartmentName duplicate kontrolü ---
            var exists = await _unitOfWork.Departments.ExistsAsync(
                d => d.DepartmentName.ToLower() == departmentDto.DepartmentName.ToLower(),cancellationToken);

            if (exists)
            {
                return Result<DepartmentDto>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = $"DepartmentName '{departmentDto.DepartmentName}' already exists."
                });
            }

            // --- Create işlemi ---
            var department = _mapper.Map<Department>(departmentDto);
            var created = await _unitOfWork.Departments.CreateAsync(department, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<DepartmentDto>.Success(_mapper.Map<DepartmentDto>(created));
        }

        // ---------------- UPDATE ----------------
        public async Task<Result<DepartmentDtoForUpdate>> UpdateDepartmentAsync(DepartmentDtoForUpdate departmentDto, int id, CancellationToken cancellationToken = default)
        {
            // 1️⃣ Önce ID kontrolü: Department var mı?
            var departmentEntity = await _unitOfWork.Departments.GetByIdAsync(id, true, cancellationToken);
            if (departmentEntity == null)
                return Result<DepartmentDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Department with id {id} not found"
                });

            // 2️⃣ DepartmentName duplicate kontrolü (case-insensitive, id hariç)
            var exists = await _unitOfWork.Departments.ExistsAsync(
                d => d.DepartmentName.ToLower() == departmentDto.DepartmentName.ToLower() && d.DepartmentID != id,
                cancellationToken);

            if (exists)
            {
                return Result<DepartmentDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = $"DepartmentName '{departmentDto.DepartmentName}' already exists."
                });
            }

            // 3️⃣ Mapping ve update işlemi
            _mapper.Map(departmentDto, departmentEntity);
            _unitOfWork.Departments.Update(departmentEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 4️⃣ Başarılı dönüş
            return Result<DepartmentDtoForUpdate>.Success(_mapper.Map<DepartmentDtoForUpdate>(departmentEntity));
        }

        // ---------------- DELETE ----------------
        public async Task<Result<bool>> DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id, false, cancellationToken);
            if (department == null)
                return Result<bool>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Department with id {id} not found"
                });

            _unitOfWork.Departments.Delete(id);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}