using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Statistics;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class GetStatisticsRequestValidator : AbstractValidator<GetStatisticsRequest>
    {
        public GetStatisticsRequestValidator()
        {
            RuleFor(x => x.From).NotNull();
            RuleFor(x => x.To).NotNull();
            RuleFor(x => x).Must(x => !x.From.HasValue || !x.To.HasValue || x.From.Value <= x.To.Value)
                .WithMessage("From date must be earlier than or equal to To date.");
        }
    }
}
