using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class MenuTemplateConfiguration : IEntityTypeConfiguration<MenuTemplate>
{
    public void Configure(EntityTypeBuilder<MenuTemplate> builder)
    {
        builder.ToTable("MenuTemplates");
        builder.ConfigureBaseEntity();

        builder.Property(t => t.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(t => t.LayoutJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.Property(t => t.MetadataJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.HasOne(t => t.CreatedBy)
            .WithMany()
            .HasForeignKey(t => t.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Instances)
            .WithOne(i => i.Template)
            .HasForeignKey(i => i.TemplateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
