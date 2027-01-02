using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Students;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
    {
        public UpdateStudentRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Surnames).MaximumLength(300);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.BirthDate).NotEmpty();
            RuleFor(x => x.Phone).MaximumLength(50);
            RuleFor(x => x.Level).NotNull();
            RuleFor(x => x.Level).IsInEnum().When(x => x.Level.HasValue);
        }
    }
}
