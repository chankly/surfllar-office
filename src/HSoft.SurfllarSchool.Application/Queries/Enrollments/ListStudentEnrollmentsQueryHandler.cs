using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    internal sealed class ListStudentEnrollmentsQueryHandler
        : IRequestHandler<ListStudentEnrollmentsQuery, Result<IReadOnlyList<StudentEnrollmentResponse>, AppError>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public ListStudentEnrollmentsQueryHandler(
            IStudentRepository studentRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _studentRepository = studentRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<IReadOnlyList<StudentEnrollmentResponse>, AppError>> Handle(
            ListStudentEnrollmentsQuery request,
            CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdReadOnly(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<IReadOnlyList<StudentEnrollmentResponse>, AppError>(AppError.NotFound("Student not found."));

            var enrollments = await _enrollmentRepository.GetByStudentAsync(student.Id, cancellationToken);

            var response = enrollments
                .Select(e => new StudentEnrollmentResponse(
                    e.Id,
                    e.SurfClassId,
                    e.SurfClass.ScheduledAt,
                    e.SurfClass.Spot,
                    e.Status,
                    e.Comment,
                    e.Attachments
                        .OrderBy(a => a.UploadedAt)
                        .Select(MapAttachment)
                        .ToList()))
                .ToList();

            return Result.Success<IReadOnlyList<StudentEnrollmentResponse>, AppError>(response);
        }

        private static AttachmentResponse MapAttachment(Attachment attachment) =>
            new(
                attachment.Id,
                attachment.EnrollmentId,
                attachment.FileName,
                attachment.ContentType,
                attachment.SizeBytes,
                attachment.UploadedAt);
    }
}
