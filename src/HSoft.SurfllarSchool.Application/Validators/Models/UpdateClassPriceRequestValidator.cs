using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Classes;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class UpdateClassPriceRequestValidator : AbstractValidator<UpdateClassPriceRequest>
    {
        public UpdateClassPriceRequestValidator()
        {
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).Must(p => decimal.Round(p, 2) == p)
                .WithMessage("Price must have at most two decimals.");
        }
    }
}
