using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    internal sealed class ListAttachmentsQueryHandler
        : IRequestHandler<ListAttachmentsQuery, Result<IReadOnlyList<AttachmentResponse>, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public ListAttachmentsQueryHandler(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<IReadOnlyList<AttachmentResponse>, AppError>> Handle(
            ListAttachmentsQuery request,
            CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetWithAttachmentsAsync(request.EnrollmentId, cancellationToken);
            if (enrollment is null)
                return Result.Failure<IReadOnlyList<AttachmentResponse>, AppError>(AppError.NotFound("Enrollment not found."));

            var response = enrollment.Attachments
                .OrderBy(a => a.UploadedAt)
                .Select(MapAttachment)
                .ToList();

            return Result.Success<IReadOnlyList<AttachmentResponse>, AppError>(response);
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
