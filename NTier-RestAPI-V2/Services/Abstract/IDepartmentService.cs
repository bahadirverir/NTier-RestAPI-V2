using System.Dynamic;
using Entities.DataTransferObjects;
using Entities.RequestFeatures;
using Entities.ResultModel;

namespace Services.Abstract
{
    public interface IDepartmentService
    {
        Task<Result<IEnumerable<DepartmentDto>>> GetAllDepartmentsAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<DepartmentDto>> GetOneDepartmentByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<(IEnumerable<ExpandoObject> departments, MetaData metaData)>> GetDepartmentsByParametersAsync(DepartmentParameters departmentParameters, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<DepartmentDto>> CreateDepartmentAsync(DepartmentDtoForCreate departmentDto, CancellationToken cancellationToken = default);
        Task<Result<DepartmentDtoForUpdate>> UpdateDepartmentAsync(DepartmentDtoForUpdate departmentDto, int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default);
    }
}
