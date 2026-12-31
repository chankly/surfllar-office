using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    internal sealed class UpdateEnrollmentStatusCommandHandler : IRequestHandler<UpdateEnrollmentStatusCommand, Result<Guid, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public UpdateEnrollmentStatusCommandHandler(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(UpdateEnrollmentStatusCommand request, CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(request.EnrollmentId, cancellationToken);
            if (enrollment is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Enrollment not found."));

            enrollment.ChangeStatus(request.Status.Status);
            await _enrollmentRepository.Update(enrollment);

            return Result.Success<Guid, AppError>(enrollment.Id);
        }
    }
}
