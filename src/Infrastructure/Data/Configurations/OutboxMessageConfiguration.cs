using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMannagerCA.Infrastructure.Data.Entities;

namespace TaskMannagerCA.Infrastructure.Data.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.Property(x => x.OccurredAtUtc)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PayloadJson)
            .IsRequired();

        builder.Property(x => x.Attempts).IsRequired();
        
        builder.Property(x => x.CorrelationId)
            .IsRequired(false)
            .HasMaxLength(64);

        builder.HasIndex(x => x.ProcessedAtUtc);
        builder.HasIndex(x => x.OccurredAtUtc);
    }
}
