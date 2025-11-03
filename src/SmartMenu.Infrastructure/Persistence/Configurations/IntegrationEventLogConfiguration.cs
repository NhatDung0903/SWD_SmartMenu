using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Integrations;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class IntegrationEventLogConfiguration : IEntityTypeConfiguration<IntegrationEventLog>
{
    public void Configure(EntityTypeBuilder<IntegrationEventLog> builder)
    {
        builder.ToTable("IntegrationEventLogs");
        builder.ConfigureBaseEntity();

        builder.Property(e => e.SourceSystem)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(e => e.EventType)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(e => e.PayloadJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.Property(e => e.ErrorMessage)
            .HasMaxLength(EntityConfigurationConstants.DescriptionLength);

        builder.HasIndex(e => new { e.SourceSystem, e.EventType, e.CreatedAt });
    }
}
