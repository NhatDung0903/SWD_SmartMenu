using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class TemplateInstanceConfiguration : IEntityTypeConfiguration<TemplateInstance>
{
    public void Configure(EntityTypeBuilder<TemplateInstance> builder)
    {
        builder.ToTable("TemplateInstances");
        builder.ConfigureBaseEntity();

        builder.Property(i => i.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(i => i.DataJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.Property(i => i.Version)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.State)
            .HasConversion<int>()
            .IsRequired();
    }
}
