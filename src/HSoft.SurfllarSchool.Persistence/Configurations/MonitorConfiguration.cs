using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class MonitorConfiguration : IEntityTypeConfiguration<Monitor>
    {
        public void Configure(EntityTypeBuilder<Monitor> builder)
        {
            builder.ToTable("Monitors");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Photo).HasMaxLength(500);
            builder.Property(x => x.Phone).HasMaxLength(50);
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.DeletedAt);

            builder.HasIndex(x => x.Email)
                .IsUnique()
                .HasDatabaseName("UX_Monitors_Email");

            builder.HasIndex(x => x.Name)
                .HasDatabaseName("IX_Monitors_Name");

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}
