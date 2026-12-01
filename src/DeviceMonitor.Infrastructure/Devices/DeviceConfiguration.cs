using DeviceMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceMonitor.Infrastructure.Devices;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.Property(d => d.Name).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Room).HasMaxLength(100);

        builder.Property(d => d.SerialNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(d => d.SerialNumber).IsUnique();

        builder.Property(d => d.Type).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(d => d.Site)
            .WithMany()
            .HasForeignKey(d => d.SiteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}