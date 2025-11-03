using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Payments;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class PaymentIntentConfiguration : IEntityTypeConfiguration<PaymentIntent>
{
    public void Configure(EntityTypeBuilder<PaymentIntent> builder)
    {
        builder.ToTable("PaymentIntents");
        builder.ConfigureBaseEntity();

        builder.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasMaxLength(EntityConfigurationConstants.CurrencyLength)
            .IsRequired();

        builder.Property(p => p.Provider)
            .HasMaxLength(EntityConfigurationConstants.ProviderLength)
            .IsRequired();

        builder.Property(p => p.GatewayTransactionId)
            .HasMaxLength(EntityConfigurationConstants.IdentifierLength);

        builder.Property(p => p.PaymentState)
            .HasConversion<int>()
            .HasColumnName("Status")
            .IsRequired();
    }
}
