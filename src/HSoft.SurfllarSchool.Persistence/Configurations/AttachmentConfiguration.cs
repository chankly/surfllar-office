using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
    {
        public void Configure(EntityTypeBuilder<Attachment> builder)
        {
            builder.ToTable("Attachments");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.EnrollmentId).IsRequired();
            builder.Property(x => x.FileName).IsRequired().HasMaxLength(256);
            builder.Property(x => x.StoredPath).IsRequired().HasMaxLength(500);
            builder.Property(x => x.ContentType).IsRequired().HasMaxLength(100);
            builder.Property(x => x.SizeBytes).IsRequired();
            builder.Property(x => x.UploadedAt).IsRequired();

            builder.HasOne<Enrollment>()
                .WithMany(e => e.Attachments)
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.EnrollmentId)
                .HasDatabaseName("IX_Attachments_EnrollmentId");
        }
    }
}
