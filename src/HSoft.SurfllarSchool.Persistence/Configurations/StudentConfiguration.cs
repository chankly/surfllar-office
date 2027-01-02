using HSoft.SurfllarSchool.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Surnames).HasMaxLength(300);
            builder.Property(x => x.Photo).HasMaxLength(500);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
            builder.Property(x => x.BirthDate).IsRequired();
            builder.Property(x => x.Phone).HasMaxLength(50);
            builder.Property(x => x.Level).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();

            builder.HasIndex(x => x.Email)
                .IsUnique()
                .HasDatabaseName("UX_Students_Email");

            builder.HasIndex(x => x.Name)
                .HasDatabaseName("IX_Students_Name");
        }
    }
}
