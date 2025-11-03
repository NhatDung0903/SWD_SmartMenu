using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartMenu.Domain.DomainModel.Scheduling;

namespace SmartMenu.Infrastructure.Persistence.Configurations;

internal class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.ToTable("Schedules");
        builder.ConfigureBaseEntity();

        builder.Property(s => s.StartTime)
            .IsRequired();

        builder.Property(s => s.EndTime)
            .IsRequired();

        builder.Property(s => s.RecurrenceRule)
            .HasMaxLength(EntityConfigurationConstants.RecurrenceLength);

        builder.Property(s => s.Priority)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(s => s.Playlist)
            .WithMany()
            .HasForeignKey(s => s.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Device)
            .WithMany()
            .HasForeignKey(s => s.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.DeviceId, s.StartTime, s.EndTime });
    }
}
