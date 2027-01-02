using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Expenses;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class CreateExpenseRequestValidator : AbstractValidator<CreateExpenseRequest>
    {
        public CreateExpenseRequestValidator()
        {
            RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ExpenseDate).NotEmpty();
            RuleFor(x => x.Amount).GreaterThan(0).Must(a => decimal.Round(a, 2) == a)
                .WithMessage("Amount must have at most two decimals.");
            RuleFor(x => x.Type).NotNull();
            RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);
        }
    }
}
