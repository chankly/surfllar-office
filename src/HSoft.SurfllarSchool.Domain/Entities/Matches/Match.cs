using HSoft.SurfllarSchool.Domain.DomainEvents;
using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;
using HSoft.SurfllarSchool.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSoft.SurfllarSchool.Domain.Entities.Matches
{
    public sealed class Match : Entity, IAggregateRoot
    {
        private readonly List<MatchReferee> _referees = [];

        public Guid SeasonId { get; private set; }
        public string SeasonName { get; private set; } = string.Empty;
        public Guid CompetitionId { get; private set; }
        public string CompetitionName { get; private set; } = string.Empty;
        public Guid MatchdayId { get; private set; }
        public int Matchday { get; private set; }
        public TeamInfo HomeTeam { get; private set; } = null!;
        public TeamInfo AwayTeam { get; private set; } = null!;
        public DateTime ScheduledDate { get; private set; }
        public MatchStatus MatchStatus { get; private set; }
        public string Venue { get; private set; } = string.Empty;

        public IReadOnlyCollection<MatchReferee> Referees => _referees.AsReadOnly();

        private Match() { }
        private Match(Guid id) : base(id) { }

        public static Match Create(
        Guid id,
        Guid seasonId,
        string seasonName,
        Guid competitionId,
        string competitionName,
        Guid matchdayId,
        int matchday,
        TeamInfo homeTeam,
        TeamInfo awayTeam,
        DateTime scheduledDate,
        string venueName)
        {
            return new Match(id)
            {
                SeasonId = seasonId,
                SeasonName = seasonName,
                CompetitionId = competitionId,
                CompetitionName = competitionName,
                MatchdayId = matchdayId,
                Matchday = matchday,
                HomeTeam = homeTeam,
                AwayTeam = awayTeam,
                ScheduledDate = scheduledDate,
                MatchStatus = MatchStatus.Pending,
                Venue = venueName
            };
        }

        public void AddReferee(Guid refereeId, string name, RefereeRole role, string providerId) =>
            _referees.Add(MatchReferee.Create(this, refereeId, name, role, providerId));

        public void UpdateScore(int homeScore, int awayScore)
        {
            if (homeScore < 0 || awayScore < 0)
                throw new ArgumentException("Score cannot be negative.");

            if (MatchStatus == MatchStatus.Pending)
                throw new InvalidOperationException("Cannot set score on a match that has not started.");

            HomeTeam = HomeTeam.WithScore(homeScore);
            AwayTeam = AwayTeam.WithScore(awayScore);
        }

        public void UpdateStatus(MatchStatus newStatus)
        {
            if (MatchStatus == newStatus)
                return;

            if (MatchStatus == MatchStatus.FullTime)
                throw new InvalidOperationException("Cannot change the status of a match that has already ended.");

            AddDomainEvent(new MatchStatusChangedDomainEvent(Id, newStatus));
            MatchStatus = newStatus;
        }

        public void UpdateVenue(string venueName)
        {
            if (string.IsNullOrWhiteSpace(venueName))
                throw new ArgumentException("Venue name cannot be empty.");

            if (string.Equals(Venue, venueName, StringComparison.InvariantCultureIgnoreCase)) return;

            Venue = venueName;
        }
    }
}