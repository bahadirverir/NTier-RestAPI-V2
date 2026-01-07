using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Abstract
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<PagedList<Department>> GetDepartmentsByParametersAsync(DepartmentParameters departmentParameters, bool trackChanges, CancellationToken cancellationToken = default);
    }
}