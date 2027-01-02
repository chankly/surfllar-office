using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    internal sealed class ListEnrollmentsQueryHandler
        : IRequestHandler<ListEnrollmentsQuery, Result<IReadOnlyList<EnrollmentResponse>, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public ListEnrollmentsQueryHandler(
            ISurfClassRepository surfClassRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _surfClassRepository = surfClassRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<IReadOnlyList<EnrollmentResponse>, AppError>> Handle(
            ListEnrollmentsQuery request,
            CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdReadOnlyAsync(request.SurfClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<IReadOnlyList<EnrollmentResponse>, AppError>(AppError.NotFound("Class not found."));

            var enrollments = await _enrollmentRepository.GetByClassAsync(surfClass.Id, cancellationToken);

            var response = enrollments
                .Select(e => new EnrollmentResponse(
                    e.Id,
                    e.SurfClassId,
                    e.StudentId,
                    e.Student.Name,
                    e.Student.Surnames,
                    e.Student.Photo is null ? null : $"/api/students/{e.StudentId}/photo",
                    e.Status,
                    e.Comment,
                    e.Attachments
                        .OrderBy(a => a.UploadedAt)
                        .Select(MapAttachment)
                        .ToList()))
                .ToList();

            return Result.Success<IReadOnlyList<EnrollmentResponse>, AppError>(response);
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
