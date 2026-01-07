using System.Dynamic;
using Entities.DataTransferObjects;
using Entities.RequestFeatures;
using Entities.ResultModel;

namespace Services.Abstract
{
    public interface IEmployeeService
    {
        Task<Result<IEnumerable<EmployeeDto>>> GetAllEmployeesAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<EmployeeDto>> GetOneEmployeeByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<(IEnumerable<ExpandoObject> employees, MetaData metaData)>> GetEmployeesByParametersAsync(EmployeeParameters employeeParameters, bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<EmployeeDto>> CreateEmployeeAsync(EmployeeDtoForCreate employeeDto, CancellationToken cancellationToken = default);
        Task<Result<EmployeeDtoForUpdate>> UpdateEmployeeAsync(EmployeeDtoForUpdate employeeDto, int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<EmployeeDtoWithDetails>>> GetAllEmployeesWithRelationsAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<Result<EmployeeDtoWithDetails>> GetOneEmployeeWithRelationsByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
    }
}
