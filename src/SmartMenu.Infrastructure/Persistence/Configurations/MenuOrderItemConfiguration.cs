using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Orders;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal sealed class MenuOrderItemConfiguration : IEntityTypeConfiguration<MenuOrderItem>
{
    public void Configure(EntityTypeBuilder<MenuOrderItem> builder)
    {
        builder.ToTable("MenuOrderItems");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Sku)
            .HasMaxLength(EntityConfigurationConstants.IdentifierLength)
            .IsRequired();

        builder.Property(i => i.ProductName)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(i => i.UnitPrice)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.LineTotal)
            .HasColumnType("decimal(18,2)");
    }
}
