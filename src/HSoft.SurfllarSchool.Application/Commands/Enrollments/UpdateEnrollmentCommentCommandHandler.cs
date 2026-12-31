using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    internal sealed class UpdateEnrollmentCommentCommandHandler : IRequestHandler<UpdateEnrollmentCommentCommand, Result<Guid, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public UpdateEnrollmentCommentCommandHandler(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(UpdateEnrollmentCommentCommand request, CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(request.EnrollmentId, cancellationToken);
            if (enrollment is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Enrollment not found."));

            enrollment.UpdateComment(request.Comment.Comment);
            await _enrollmentRepository.Update(enrollment);

            return Result.Success<Guid, AppError>(enrollment.Id);
        }
    }
}
