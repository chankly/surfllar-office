using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Monitors;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class CreateMonitorRequestValidator : AbstractValidator<CreateMonitorRequest>
    {
        public CreateMonitorRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
            RuleFor(x => x.Photo).MaximumLength(500);
            RuleFor(x => x.Phone).MaximumLength(50);
        }
    }
}
