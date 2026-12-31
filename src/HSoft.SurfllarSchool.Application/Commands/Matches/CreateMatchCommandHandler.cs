using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.DomainEvents;
using HSoft.SurfllarSchool.Domain.Entities.Matches;
using HSoft.SurfllarSchool.Domain.ValueObjects;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Matches
{
    internal sealed class CreateMatchCommandHandler : IRequestHandler<CreateMatchCommand, Result<Guid>>
    {
        private readonly IMatchRepository _matchRepository;

        public CreateMatchCommandHandler(IMatchRepository matchRepository) =>
            _matchRepository = matchRepository;

        public async ValueTask<Result<Guid>> Handle(CreateMatchCommand request, CancellationToken cancellationToken)
        {
            var data = request.Match;

            var match = Match.Create(
                data.MatchId,
                data.SeasonId,
                data.SeasonName,
                data.CompetitionId,
                data.CompetitionName,
                data.MatchdayId,
                data.Matchday,
                TeamInfo.Create(data.HomeTeam.Id, data.HomeTeam.Name, data.HomeTeam.Abbreviation),
                TeamInfo.Create(data.AwayTeam.Id, data.AwayTeam.Name, data.AwayTeam.Abbreviation),
                data.ScheduledDate,
                data.Venue);

            match.AddDomainEvent(new MatchCreatedDomainEvent(data.MatchId));
            await _matchRepository.Add(match);

            return Result.Success(match.Id);
        }
    }
}
