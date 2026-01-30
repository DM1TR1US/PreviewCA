
using TaskMannagerCA.Domain.Entities;

namespace TaskMannagerCA.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TaskCard> TaskCards { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    
    void SetExpectedRowVersion(TaskCard entity, byte[] expectedRowVersion);
}
