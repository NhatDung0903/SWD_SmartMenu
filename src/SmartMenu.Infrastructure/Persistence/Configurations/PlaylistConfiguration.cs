using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Playlists;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
{
    public void Configure(EntityTypeBuilder<Playlist> builder)
    {
        builder.ToTable("Playlists");
        builder.ConfigureBaseEntity();

        builder.Property(p => p.Name)
            .HasMaxLength(EntityConfigurationConstants.NameLength)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(EntityConfigurationConstants.DescriptionLength);

        builder.Property(p => p.LifecycleStatus)
            .HasConversion<int>()
            .HasColumnName("Status")
            .IsRequired();

        builder.HasMany(p => p.Items)
            .WithOne(i => i.Playlist)
            .HasForeignKey(i => i.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.CreatedBy)
            .WithMany()
            .HasForeignKey(p => p.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
