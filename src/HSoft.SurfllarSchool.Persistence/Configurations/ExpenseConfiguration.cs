using HSoft.SurfllarSchool.Domain.Entities.Expenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
            builder.Property(x => x.ExpenseDate).IsRequired();
            builder.Property(x => x.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.Type).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.CreatedByMonitorId).IsRequired();
            builder.Property(x => x.DeletedAt);

            builder.HasIndex(x => x.ExpenseDate)
                .HasDatabaseName("IX_Expenses_ExpenseDate");

            builder.HasIndex(x => x.Type)
                .HasDatabaseName("IX_Expenses_Type");

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}
