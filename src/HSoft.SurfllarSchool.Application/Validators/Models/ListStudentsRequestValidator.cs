using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Students;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class ListStudentsRequestValidator : AbstractValidator<ListStudentsRequest>
    {
        public ListStudentsRequestValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Level).IsInEnum().When(x => x.Level.HasValue);
        }
    }
}
