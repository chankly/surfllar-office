using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Expenses;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class ListExpensesRequestValidator : AbstractValidator<ListExpensesRequest>
    {
        public ListExpensesRequestValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);
            RuleFor(x => x).Must(x => !x.From.HasValue || !x.To.HasValue || x.From.Value <= x.To.Value)
                .WithMessage("From date must be earlier than or equal to To date.");
        }
    }
}
