using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Classes;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class ListClassesRequestValidator : AbstractValidator<ListClassesRequest>
    {
        public ListClassesRequestValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x)
                .Must(x => !x.From.HasValue || !x.To.HasValue || x.From.Value <= x.To.Value)
                .WithMessage("'From' must be earlier than or equal to 'To'.");
        }
    }
}
