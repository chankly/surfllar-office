using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Matches
{
    public sealed class MatchReferee : Entity
    {
        public Match Match { get; private set; } = null!;
        public Guid RefereeId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public RefereeRole RefereeRole { get; private set; }
        public string? ProviderId { get; private set; }

        private MatchReferee() { }

        internal static MatchReferee Create(Match match, Guid refereeId, string name, RefereeRole refereeRole, string? providerId)
        {
            return new MatchReferee
            {
                Match = match,
                RefereeId = refereeId,
                Name = name,
                RefereeRole = refereeRole,
                ProviderId = providerId
            };
        }
    }
}
