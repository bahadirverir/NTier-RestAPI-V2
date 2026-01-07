using Entities.DataTransferObjects;
using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstract;
using Repositories.RepositoryExtensions;

namespace Repositories.Concrete
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PagedList<Employee>> GetEmployeesByParametersAsync(EmployeeParameters employeeParameters, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employees = trackChanges
                ? _context.Employees
                : _context.Employees.AsNoTracking();

            employees = employees
               .FilterEmployees(employeeParameters)
               .Search(employeeParameters.FirstName, employeeParameters.LastName)
               .Sort(employeeParameters.OrderBy);

            return await PagedList<Employee>.ToPagedListAsync(
                employees,
                employeeParameters.PageNumber,
                employeeParameters.PageSize,
                cancellationToken);
        }

        public async Task<IEnumerable<EmployeeDtoWithDetails>> GetAllEmployeesWithRelationsAsync(bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employees = trackChanges
                ? _context.Employees
                : _context.Employees.AsNoTracking();

            var result = await employees
                .Select(e => new EmployeeDtoWithDetails
                {
                    EmployeeID = e.EmployeeID,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Salary = e.Salary,
                    Email = e.Email,
                    DepartmentID = e.DepartmentID,
                    DepartmentName = e.Department.DepartmentName, 
                    JobID = e.JobID,
                    JobTitle = e.Job.JobTitle                     
                })
                .ToListAsync(cancellationToken);
            
            return result;
        }

        public async Task<EmployeeDtoWithDetails> GetOneEmployeeWithRelationsByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
        {
            var employees = trackChanges
                ? _context.Employees
                : _context.Employees.AsNoTracking();
            
            var result = await employees
                .Where(e => e.EmployeeID == id)
                .Select(e => new EmployeeDtoWithDetails
                {
                    EmployeeID = e.EmployeeID,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Salary = e.Salary,
                    Email = e.Email,
                    DepartmentID = e.DepartmentID,
                    DepartmentName = e.Department.DepartmentName,
                    JobID = e.JobID,
                    JobTitle = e.Job.JobTitle
                })
                .FirstOrDefaultAsync(cancellationToken);
            
            return result;
        }
    }
}