using Mediator;

namespace HSoft.SurfllarSchool.Domain.DomainEvents
{
    public sealed record MatchCreatedDomainEvent(Guid matchId) : INotification;
}
