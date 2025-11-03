using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Logging;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.ConfigureBaseEntity();

        builder.Property(a => a.Action)
            .HasMaxLength(EntityConfigurationConstants.ActionLength)
            .IsRequired();

        builder.Property(a => a.EntityType)
            .HasMaxLength(EntityConfigurationConstants.EntityTypeLength)
            .IsRequired();

        builder.Property(a => a.Severity)
            .HasMaxLength(EntityConfigurationConstants.SeverityLength)
            .IsRequired();

        builder.Property(a => a.DetailsJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.HasIndex(a => a.CreatedAt);

        builder.HasOne(a => a.Actor)
            .WithMany()
            .HasForeignKey(a => a.ActorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
