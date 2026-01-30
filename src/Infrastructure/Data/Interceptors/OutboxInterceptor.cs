using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TaskMannagerCA.Domain.Entities;
using TaskMannagerCA.Infrastructure.Data.Entities;

namespace TaskMannagerCA.Infrastructure.Data.Interceptors;

public class OutboxInterceptor() : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    
    public void UpdateEntities(DbContext? context)
    {
        if (context == null) return;
        
        var taskCards = context.ChangeTracker
            .Entries<TaskCard>()
            .ToList();
        
        foreach (var taskCard in taskCards)
        {
            var eventType = taskCard.State switch
            {
                EntityState.Added => "TaskCard.Created",
                EntityState.Modified => "TaskCard.Updated",
                EntityState.Deleted => "TaskCard.Deleted",
                _ => null
            };
            
            if (eventType is null)
                continue;
            
            if (taskCard.State == EntityState.Modified)
            {
                var hasBusinessChanges =
                    taskCard.Property(x => x.Title).IsModified ||
                    taskCard.Property(x => x.Description).IsModified ||
                    taskCard.Property(x => x.DueDate).IsModified ||
                    taskCard.Property(x => x.Status).IsModified;

                if (!hasBusinessChanges)
                    continue;
            }
            
            var payload = JsonSerializer.Serialize(new
            {
                taskCard.Entity.PublicId, 
                taskCard.Entity.Title
            });
            
            context.Set<OutboxMessage>().Add(new OutboxMessage(eventType, payload));
        }
    }
}
