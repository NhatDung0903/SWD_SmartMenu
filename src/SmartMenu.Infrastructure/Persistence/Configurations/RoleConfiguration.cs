using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Auth;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.ConfigureBaseEntity();

        builder.Property(r => r.Name)
            .HasMaxLength(EntityConfigurationConstants.RoleNameLength)
            .IsRequired();

        builder.Property(r => r.PermissionsJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.HasIndex(r => r.Name)
            .IsUnique();
    }
}
