using FluentValidation;
using HSoft.SurfllarSchool.Application.Commands.Matches;
using HSoft.SurfllarSchool.Application.Repositories;

namespace HSoft.SurfllarSchool.Application.Validators.Commands
{
    /// <summary>
    /// Business-rule validation for <see cref="CreateMatchCommand"/>. Runs inside the Mediator
    /// ValidationBehavior (after the request's shape has already been validated by the controller filter).
    /// </summary>
    public sealed class CreateMatchCommandValidator : AbstractValidator<CreateMatchCommand>
    {
        private readonly IMatchRepository _matchRepository;

        public CreateMatchCommandValidator(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;

            RuleFor(x => x.Match.MatchId)
                .MustAsync(NotAlreadyExist)
                .WithMessage("A match with the specified Id already exists.");
        }

        private async Task<bool> NotAlreadyExist(Guid matchId, CancellationToken cancellationToken) =>
            !await _matchRepository.ExistsAsync(matchId, cancellationToken);
    }
}
