using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Playlists;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class PlaylistItemConfiguration : IEntityTypeConfiguration<PlaylistItem>
{
    public void Configure(EntityTypeBuilder<PlaylistItem> builder)
    {
        builder.ToTable("PlaylistItems");
        builder.ConfigureBaseEntity();

        builder.Property(i => i.DisplayOrder)
            .IsRequired();

        builder.Property(i => i.DurationSeconds)
            .IsRequired();

        builder.HasIndex(i => new { i.PlaylistId, i.DisplayOrder })
            .IsUnique();

        builder.HasOne(i => i.TemplateInstance)
            .WithMany()
            .HasForeignKey(i => i.TemplateInstanceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
