namespace HSoft.SurfllarSchool.Application.Models.Matches
{
    /// <summary>
    /// Payload to create a new match. Referees are assigned through a separate endpoint.
    /// </summary>
    public sealed record CreateMatchRequest
    {
        /// <summary>Client-supplied identifier for the match. Must not already exist.</summary>
        public Guid MatchId { get; init; }

        public Guid SeasonId { get; init; }
        public string SeasonName { get; init; } = string.Empty;

        public Guid CompetitionId { get; init; }
        public string CompetitionName { get; init; } = string.Empty;

        public Guid MatchdayId { get; init; }
        public int Matchday { get; init; }

        public TeamInfoRequest HomeTeam { get; init; } = null!;
        public TeamInfoRequest AwayTeam { get; init; } = null!;

        public DateTime ScheduledDate { get; init; }
        public string Venue { get; init; } = string.Empty;
    }

    public sealed record TeamInfoRequest
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Abbreviation { get; init; } = string.Empty;
    }
}
