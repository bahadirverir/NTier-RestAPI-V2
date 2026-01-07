
namespace Repositories.Abstract
{
    public interface IUnitOfWork : IDisposable
    {
        IDepartmentRepository Departments { get; }
        IEmployeeRepository Employees { get; }
        IJobRepository Jobs { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
