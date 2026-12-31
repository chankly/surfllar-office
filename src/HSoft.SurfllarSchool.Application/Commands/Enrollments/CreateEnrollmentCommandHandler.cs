using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    internal sealed class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, Result<Guid, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public CreateEnrollmentCommandHandler(
            ISurfClassRepository surfClassRepository,
            IStudentRepository studentRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _surfClassRepository = surfClassRepository;
            _studentRepository = studentRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdReadOnlyAsync(request.SurfClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Class not found."));

            var student = await _studentRepository.GetByIdReadOnly(request.Enrollment.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Student not found."));

            if (await _enrollmentRepository.ExistsAsync(surfClass.Id, student.Id, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("The student is already enrolled in this class."));

            var enrollment = Enrollment.Create(Guid.NewGuid(), surfClass.Id, student.Id);
            await _enrollmentRepository.Add(enrollment);

            return Result.Success<Guid, AppError>(enrollment.Id);
        }
    }
}
