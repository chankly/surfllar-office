using FluentValidation;
using HSoft.SurfllarSchool.Application.Models.Enrollments;

namespace HSoft.SurfllarSchool.Application.Validators.Models
{
    public sealed class UpdateEnrollmentCommentRequestValidator : AbstractValidator<UpdateEnrollmentCommentRequest>
    {
        public UpdateEnrollmentCommentRequestValidator()
        {
            RuleFor(x => x.Comment).MaximumLength(2000);
        }
    }
}
