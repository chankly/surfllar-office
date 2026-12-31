using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Enrollments;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class CreateEnrollmentRequestValidator : AbstractValidator<CreateEnrollmentRequest>
    {
        public CreateEnrollmentRequestValidator()
        {
            RuleFor(x => x.StudentId).NotEmpty();
        }
    }
}
