using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class SurfClassConfiguration : IEntityTypeConfiguration<SurfClass>
    {
        public void Configure(EntityTypeBuilder<SurfClass> builder)
        {
            builder.ToTable("SurfClasses");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.ScheduledAt).IsRequired();
            builder.Property(x => x.Spot).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Price).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.MonitorId).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.CreatedByMonitorId).IsRequired();
            builder.Property(x => x.DeletedAt);

            builder.HasOne<Monitor>()
                .WithMany()
                .HasForeignKey(x => x.MonitorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.MonitorId, x.ScheduledAt })
                .IsUnique()
                .HasFilter("[DeletedAt] IS NULL")
                .HasDatabaseName("UX_SurfClasses_MonitorId_ScheduledAt");

            builder.HasIndex(x => x.ScheduledAt)
                .HasDatabaseName("IX_SurfClasses_ScheduledAt");

            builder.HasIndex(x => x.Spot)
                .HasDatabaseName("IX_SurfClasses_Spot");

            builder.HasIndex(x => x.MonitorId)
                .HasDatabaseName("IX_SurfClasses_MonitorId");

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}
