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
    public class EmployeeService : IEmployeeService
    {
        private readonly IMapper _mapper;
        private readonly IDataShaper<EmployeeDto> _shaper;
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper, IDataShaper<EmployeeDto> shaper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _shaper = shaper;
        }

        // ---------------- GET ALL ----------------
        public async Task<Result<IEnumerable<EmployeeDto>>> GetAllEmployeesAsync(bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employees = await _unitOfWork.Employees.GetAllAsync(trackChanges, cancellationToken);
            return Result<IEnumerable<EmployeeDto>>.Success(_mapper.Map<IEnumerable<EmployeeDto>>(employees));
        }

        // ---------------- GET ONE ----------------
        public async Task<Result<EmployeeDto>> GetOneEmployeeByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, trackChanges, cancellationToken);
            if (employee == null)
                return Result<EmployeeDto>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Employee with id {id} not found"
                });

            return Result<EmployeeDto>.Success(_mapper.Map<EmployeeDto>(employee));
        }

        // ---------------- GET WITH PARAMETERS ----------------
        public async Task<Result<(IEnumerable<ExpandoObject> employees, MetaData metaData)>> GetEmployeesByParametersAsync(EmployeeParameters employeeParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employeesWithMetaData = await _unitOfWork.Employees.GetEmployeesByParametersAsync(employeeParameters, trackChanges, cancellationToken);
            var employeesDto = _mapper.Map<IEnumerable<EmployeeDto>>(employeesWithMetaData);
            var shapedData = _shaper.ShapeData(employeesDto, employeeParameters.Fields);

            return Result<(IEnumerable<ExpandoObject>, MetaData)>.Success((shapedData, employeesWithMetaData.MetaData));
        }

        // ---------------- CREATE ----------------
        public async Task<Result<EmployeeDto>> CreateEmployeeAsync(EmployeeDtoForCreate employeeDto, CancellationToken cancellationToken = default)
        {
            var validationErrors = new List<(string Field, string Error)>();

            // --- Duplicate kontrolü ---
            var exists = await _unitOfWork.Employees.ExistsAsync(
                e => e.FirstName == employeeDto.FirstName &&
                    e.LastName == employeeDto.LastName &&
                    e.DepartmentID == employeeDto.DepartmentID &&
                    e.JobID == employeeDto.JobID,
                cancellationToken);

            if (exists)
            {
                return Result<EmployeeDto>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = "An employee with the same name, department, and job already exists."
                });
            }

            // --- Department existence check ---
            var departmentExists = await _unitOfWork.Departments.ExistsAsync(d => d.DepartmentID == employeeDto.DepartmentID, cancellationToken);
            if (!departmentExists)
                validationErrors.Add(("DepartmentID", $"Department with id {employeeDto.DepartmentID} not found."));

            // --- Job existence check ---
            var jobExists = await _unitOfWork.Jobs.ExistsAsync(j => j.JobID == employeeDto.JobID, cancellationToken);
            if (!jobExists)
                validationErrors.Add(("JobID", $"Job with id {employeeDto.JobID} not found."));

            // --- Eğer herhangi bir hata varsa dön ---
            if (validationErrors.Any())
            {
                var errorDetails = validationErrors
                    .GroupBy(x => x.Field)
                    .Select(g => new 
                    { 
                        Field = g.Key,
                        Errors = g.Select(x => x.Error).ToArray()
                    })
                    .ToArray();

                return Result<EmployeeDto>.Failure(new ErrorDetails
                {
                    StatusCode = 422,
                    Message = errorDetails
                });
            }

            // --- Create işlemi ---
            var employee = _mapper.Map<Employee>(employeeDto);
            var createdEmployee = await _unitOfWork.Employees.CreateAsync(employee, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<EmployeeDto>.Success(_mapper.Map<EmployeeDto>(createdEmployee));
        }

        // ---------------- UPDATE ----------------
        public async Task<Result<EmployeeDtoForUpdate>> UpdateEmployeeAsync(EmployeeDtoForUpdate employeeDto, int id, CancellationToken cancellationToken = default)
        {
            var employeeEntity = await _unitOfWork.Employees.GetByIdAsync(id, true, cancellationToken);
            if (employeeEntity == null)
            {
                return Result<EmployeeDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Employee with id {id} not found"
                });
            }

            // --- Duplicate kontrolü ---
            var exists = await _unitOfWork.Employees.ExistsAsync(
                e => e.FirstName == employeeDto.FirstName &&
                    e.LastName == employeeDto.LastName &&
                    e.DepartmentID == employeeDto.DepartmentID &&
                    e.JobID == employeeDto.JobID,
                cancellationToken);

            if (exists)
            {
                return Result<EmployeeDtoForUpdate>.Failure(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = "An employee with the same name, department, and job already exists."
                });
            }

            // 3️⃣ Mapping ve update işlemi
            _mapper.Map(employeeDto, employeeEntity);
            _unitOfWork.Employees.Update(employeeEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 4️⃣ Başarılı dönüş
            return Result<EmployeeDtoForUpdate>.Success(_mapper.Map<EmployeeDtoForUpdate>(employeeEntity));
        }

        // ---------------- DELETE ----------------
        public async Task<Result<bool>> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, false, cancellationToken);
            if (employee == null)
            {
                return Result<bool>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Employee with id {id} not found"
                });
            }

            _unitOfWork.Employees.Delete(id);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }

        // ---------------- GET WITH RELATIONS ----------------
        public async Task<Result<IEnumerable<EmployeeDtoWithDetails>>> GetAllEmployeesWithRelationsAsync(bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employeesWithDetails = await _unitOfWork.Employees.GetAllEmployeesWithRelationsAsync(trackChanges, cancellationToken);
            return Result<IEnumerable<EmployeeDtoWithDetails>>.Success(employeesWithDetails);
        }

        // ---------------- GET ONE WITH RELATIONS ----------------
        public async Task<Result<EmployeeDtoWithDetails>> GetOneEmployeeWithRelationsByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employeeWithDetails = await _unitOfWork.Employees.GetOneEmployeeWithRelationsByIdAsync(id, trackChanges, cancellationToken);
            if (employeeWithDetails == null)
            {
                return Result<EmployeeDtoWithDetails>.Failure(new ErrorDetails
                {
                    StatusCode = 404,
                    Message = $"Employee with id {id} not found"
                });
            }

            return Result<EmployeeDtoWithDetails>.Success(employeeWithDetails);
        }
    }
}
