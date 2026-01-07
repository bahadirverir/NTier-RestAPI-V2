using Entities.DataTransferObjects;
using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Abstract
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<PagedList<Employee>> GetEmployeesByParametersAsync(EmployeeParameters employeeParameters, bool trackChanges, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeDtoWithDetails>> GetAllEmployeesWithRelationsAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<EmployeeDtoWithDetails> GetOneEmployeeWithRelationsByIdAsync(int employeeId, bool trackChanges, CancellationToken cancellationToken = default);
    } 
}