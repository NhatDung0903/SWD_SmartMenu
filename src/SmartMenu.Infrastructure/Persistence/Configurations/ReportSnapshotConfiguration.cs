using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Reports;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class ReportSnapshotConfiguration : IEntityTypeConfiguration<ReportSnapshot>
{
    public void Configure(EntityTypeBuilder<ReportSnapshot> builder)
    {
        builder.ToTable("ReportSnapshots");
        builder.ConfigureBaseEntity();

        builder.Property(r => r.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(r => r.PayloadJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.Property(r => r.GeneratedAt)
            .IsRequired();

        builder.HasIndex(r => r.GeneratedAt);
    }
}
