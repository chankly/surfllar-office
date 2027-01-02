using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Classes;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class CreateClassRequestValidator : AbstractValidator<CreateClassRequest>
    {
        public CreateClassRequestValidator()
        {
            RuleFor(x => x.ScheduledAt).NotEmpty();
            RuleFor(x => x.Spot).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).Must(p => decimal.Round(p, 2) == p)
                .WithMessage("Price must have at most two decimals.");
            RuleFor(x => x.MonitorId).NotEmpty();
        }
    }
}
