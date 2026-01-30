using System.Reflection;
using TaskMannagerCA.Application.Common.Interfaces;
using TaskMannagerCA.Domain.Entities;
using TaskMannagerCA.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskMannagerCA.Infrastructure.Data.Entities;

namespace TaskMannagerCA.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options), IApplicationDbContext
{
    public DbSet<TaskCard> TaskCards => Set<TaskCard>();
    
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
    }

    public void SetExpectedRowVersion(TaskCard entity, byte[] expectedRowVersion)
    {
        Entry(entity).Property(x => x.RowVersion).OriginalValue = expectedRowVersion;
    }
}
