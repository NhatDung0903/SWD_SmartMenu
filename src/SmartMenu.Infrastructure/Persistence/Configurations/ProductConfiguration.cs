using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Menus;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.ConfigureBaseEntity();

        builder.Property(p => p.Sku)
            .HasMaxLength(EntityConfigurationConstants.IdentifierLength)
            .IsRequired();

        builder.Property(p => p.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(EntityConfigurationConstants.DescriptionLength);

        builder.Property(p => p.BasePrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(EntityConfigurationConstants.UrlLength);

        builder.Property(p => p.NutritionJson)
            .HasMaxLength(EntityConfigurationConstants.JsonLength)
            .IsRequired();

        builder.Property(p => p.Availability)
            .HasDefaultValue(true);

        builder.HasIndex(p => p.Sku).IsUnique();
    }
}
