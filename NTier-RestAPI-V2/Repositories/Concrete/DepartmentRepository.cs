using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstract;
using Repositories.RepositoryExtensions;

namespace Repositories.Concrete
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PagedList<Department>> GetDepartmentsByParametersAsync(DepartmentParameters departmentParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var departments = trackChanges
                ? _context.Departments
                : _context.Departments.AsNoTracking();

            departments = departments
                .Search(departmentParameters.DepartmentName)
                .Sort(departmentParameters.OrderBy);  
            
            return await PagedList<Department>.ToPagedListAsync(
                departments,
                departmentParameters.PageNumber,
                departmentParameters.PageSize,
                cancellationToken);
        }   
    }
} 