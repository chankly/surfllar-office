using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Matches;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    /// <summary>
    /// Shape validation for <see cref="CreateMatchRequest"/>: ensures no required field is empty.
    /// Triggered by the controller's FluentValidationFilter before the command is dispatched.
    /// Business rules (e.g. uniqueness of the match Id) live in the command validator.
    /// </summary>
    public sealed class CreateMatchRequestValidator : AbstractValidator<CreateMatchRequest>
    {
        public CreateMatchRequestValidator()
        {
            RuleFor(x => x.MatchId).NotEmpty();

            RuleFor(x => x.SeasonId).NotEmpty();
            RuleFor(x => x.SeasonName).NotEmpty().MaximumLength(200);

            RuleFor(x => x.CompetitionId).NotEmpty();
            RuleFor(x => x.CompetitionName).NotEmpty().MaximumLength(200);

            RuleFor(x => x.MatchdayId).NotEmpty();
            RuleFor(x => x.Matchday).GreaterThan(0);

            RuleFor(x => x.ScheduledDate).NotEmpty();
            RuleFor(x => x.Venue).NotEmpty().MaximumLength(200);

            RuleFor(x => x.HomeTeam).NotNull().SetValidator(new TeamInfoRequestValidator());
            RuleFor(x => x.AwayTeam).NotNull().SetValidator(new TeamInfoRequestValidator());
        }
    }

    public sealed class TeamInfoRequestValidator : AbstractValidator<TeamInfoRequest>
    {
        public TeamInfoRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Abbreviation).NotEmpty().MaximumLength(20);
        }
    }
}
