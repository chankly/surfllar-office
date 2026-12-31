using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Enrollments;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class UpdateEnrollmentStatusRequestValidator : AbstractValidator<UpdateEnrollmentStatusRequest>
    {
        public UpdateEnrollmentStatusRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
