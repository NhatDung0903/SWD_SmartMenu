using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Menus;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class ProductPriceHistoryConfiguration : IEntityTypeConfiguration<ProductPriceHistory>
{
    public void Configure(EntityTypeBuilder<ProductPriceHistory> builder)
    {
        builder.ToTable("ProductPriceHistory");
        builder.ConfigureBaseEntity();

        builder.Property(p => p.OldPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.NewPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.ChangedByUserId)
            .IsRequired();

        builder.HasOne(p => p.Product)
            .WithMany()
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
