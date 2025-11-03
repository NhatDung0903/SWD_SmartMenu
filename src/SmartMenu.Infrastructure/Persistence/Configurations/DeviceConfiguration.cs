using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Devices;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Devices");
        builder.ConfigureBaseEntity();

        builder.Property(d => d.Identifier)
            .HasMaxLength(EntityConfigurationConstants.IdentifierLength)
            .IsRequired();

        builder.Property(d => d.DeviceState)
            .HasConversion<int>()
            .HasColumnName("Status")
            .IsRequired();

        builder.Property(d => d.PairingCode)
            .HasMaxLength(EntityConfigurationConstants.PairingCodeLength);

        builder.HasIndex(d => d.Identifier)
            .IsUnique();
    }
}
