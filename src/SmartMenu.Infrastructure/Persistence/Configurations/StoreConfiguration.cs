using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Devices;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("Stores");
        builder.ConfigureBaseEntity();

        builder.Property(s => s.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(s => s.Address)
            .HasMaxLength(EntityConfigurationConstants.DescriptionLength)
            .IsRequired();

        builder.HasOne(s => s.Manager)
            .WithMany()
            .HasForeignKey(s => s.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Devices)
            .WithOne(d => d.Store)
            .HasForeignKey(d => d.StoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
