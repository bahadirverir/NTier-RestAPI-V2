using Repositories.Abstract;

namespace Repositories.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IDepartmentRepository Departments { get; }
        public IEmployeeRepository Employees { get; }
        public IJobRepository Jobs { get; }

        public UnitOfWork(ApplicationDbContext context,
                          IDepartmentRepository departmentRepository,
                          IEmployeeRepository employeeRepository,
                          IJobRepository jobRepository)
        {
            _context = context;
            Departments = departmentRepository;
            Employees = employeeRepository;
            Jobs = jobRepository;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}