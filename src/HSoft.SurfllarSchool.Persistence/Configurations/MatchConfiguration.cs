using HSoft.SurfllarSchool.Domain.Entities.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SurfllarSchool.Persistence.Configurations
{
    internal class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.ToTable("Matches");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SeasonId).IsRequired();
            builder.Property(x => x.SeasonName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.CompetitionId).IsRequired();
            builder.Property(x => x.CompetitionName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.MatchdayId).IsRequired();
            builder.Property(x => x.Matchday).IsRequired();
            builder.Property(x => x.ScheduledDate).IsRequired();
            builder.Property(x => x.MatchStatus).IsRequired();

            // ── Indexes ────────────────────────────────────────────────────────

            // Filter by competition + season (most scoped queries start here)
            builder.HasIndex(x => x.CompetitionId)
                .HasDatabaseName("IX_Matches_CompetitionId");

            builder.HasIndex(x => new { x.CompetitionId, x.SeasonId })
                .HasDatabaseName("IX_Matches_CompetitionId_SeasonId");

            // Filter and sort by matchday
            builder.HasIndex(x => x.Matchday)
                .HasDatabaseName("IX_Matches_Matchday");

            // Filter by scheduled date range
            builder.HasIndex(x => x.ScheduledDate)
                .HasDatabaseName("IX_Matches_ScheduledDate");

            // Filter by match status
            builder.HasIndex(x => x.MatchStatus)
                .HasDatabaseName("IX_Matches_MatchStatus");

            // GetSeasonsAndCompetitions: covering index for DISTINCT on these 4 columns
            builder.HasIndex(x => new { x.SeasonId, x.CompetitionId, x.SeasonName, x.CompetitionName })
                .HasDatabaseName("IX_Matches_SeasonId_CompetitionId_Names");

            builder.OwnsOne(x => x.HomeTeam, team =>
            {
                team.Property(t => t.Id).HasColumnName("HomeTeamId").IsRequired();
                team.Property(t => t.Name).HasColumnName("HomeTeam").IsRequired().HasMaxLength(200);
                team.Property(t => t.Abbreviation).HasColumnName("HomeTeamAbbreviation").IsRequired().HasMaxLength(20);
                team.Property(t => t.Score).HasColumnName("HomeScore");
            });

            builder.OwnsOne(x => x.AwayTeam, team =>
            {
                team.Property(t => t.Id).HasColumnName("AwayTeamId").IsRequired();
                team.Property(t => t.Name).HasColumnName("AwayTeam").IsRequired().HasMaxLength(200);
                team.Property(t => t.Abbreviation).HasColumnName("AwayTeamAbbreviation").IsRequired().HasMaxLength(20);
                team.Property(t => t.Score).HasColumnName("AwayScore");
            });
        }
    }

}