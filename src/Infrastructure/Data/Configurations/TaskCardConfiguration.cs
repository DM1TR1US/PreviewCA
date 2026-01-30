using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMannagerCA.Domain.Entities;

namespace TaskMannagerCA.Infrastructure.Data.Configurations;

public class TaskCardConfiguration : IEntityTypeConfiguration<TaskCard>
{
    public void Configure(EntityTypeBuilder<TaskCard> builder)
    {
        builder.ToTable("TaskCards");
        
        builder.Property(x => x.PublicId)
            .IsRequired();
        
        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}
