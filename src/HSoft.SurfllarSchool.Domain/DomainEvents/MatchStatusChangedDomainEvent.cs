using HSoft.SurfllarSchool.Domain.Enumerations;
using Mediator;

namespace HSoft.SurfllarSchool.Domain.DomainEvents
{
    public sealed record MatchStatusChangedDomainEvent(Guid matchId, MatchStatus newStatus) : INotification;
}
