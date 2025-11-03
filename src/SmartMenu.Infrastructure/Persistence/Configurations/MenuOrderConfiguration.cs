using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Orders;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal sealed class MenuOrderConfiguration : IEntityTypeConfiguration<MenuOrder>
{
    public void Configure(EntityTypeBuilder<MenuOrder> builder)
    {
        builder.ToTable("MenuOrders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.PlaylistName)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(o => o.CustomerName)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(o => o.CustomerEmail)
            .HasMaxLength(EntityConfigurationConstants.EmailLength);

        builder.Property(o => o.CustomerPhone)
            .HasMaxLength(EntityConfigurationConstants.PhoneLength);

        builder.Property(o => o.Notes)
            .HasMaxLength(EntityConfigurationConstants.DescriptionLength);

        builder.Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");

        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.MenuOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
