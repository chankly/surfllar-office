using HSoft.SurfllarSchool.Domain.Entities.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    public class MatchRefereeConfiguration : IEntityTypeConfiguration<MatchReferee>
    {
        public void Configure(EntityTypeBuilder<MatchReferee> builder)
        {
            builder.ToTable("MatchReferees");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.RefereeId)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.RefereeRole)
                .IsRequired();

            builder.HasOne(x => x.Match)
                .WithMany(x => x.Referees)
                .HasForeignKey("MatchId")
                .OnDelete(DeleteBehavior.Cascade);

            // ── Indexes ────────────────────────────────────────────────────────

            // Free-text search filters by MatchId + RefereeRole to find main referee
            builder.HasIndex("MatchId")
                .HasDatabaseName("IX_MatchReferees_MatchId");

            builder.HasIndex("MatchId", nameof(MatchReferee.RefereeRole))
                .HasDatabaseName("IX_MatchReferees_MatchId_Role");

            // GetReferees: role-first scan → MatchId join → covers Name in projection
            builder.HasIndex(nameof(MatchReferee.RefereeRole), "MatchId", nameof(MatchReferee.Name))
                .HasDatabaseName("IX_MatchReferees_Role_MatchId_Name");
        }
    }
}