using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.SurfClassId).IsRequired();
            builder.Property(x => x.StudentId).IsRequired();
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.Comment).HasMaxLength(2000);

            builder.HasOne(x => x.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SurfClass)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(x => x.SurfClassId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.SurfClassId, x.StudentId })
                .IsUnique()
                .HasDatabaseName("UX_Enrollments_SurfClassId_StudentId");

            builder.HasIndex(x => x.SurfClassId)
                .HasDatabaseName("IX_Enrollments_SurfClassId");

            builder.HasIndex(x => x.StudentId)
                .HasDatabaseName("IX_Enrollments_StudentId");
        }
    }
}
