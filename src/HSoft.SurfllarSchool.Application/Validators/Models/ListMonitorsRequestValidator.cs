using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Monitors;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class ListMonitorsRequestValidator : AbstractValidator<ListMonitorsRequest>
    {
        public ListMonitorsRequestValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }
}
