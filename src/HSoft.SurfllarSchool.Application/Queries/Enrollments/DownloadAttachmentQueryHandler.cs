using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    internal sealed class DownloadAttachmentQueryHandler : IRequestHandler<DownloadAttachmentQuery, Result<AttachmentDownload, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IFileStorage _fileStorage;

        public DownloadAttachmentQueryHandler(IEnrollmentRepository enrollmentRepository, IFileStorage fileStorage)
        {
            _enrollmentRepository = enrollmentRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<AttachmentDownload, AppError>> Handle(
            DownloadAttachmentQuery request,
            CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetByAttachmentIdAsync(request.AttachmentId, cancellationToken);
            var attachment = enrollment?.Attachments.FirstOrDefault(a => a.Id == request.AttachmentId);
            if (attachment is null)
                return Result.Failure<AttachmentDownload, AppError>(AppError.NotFound("Attachment not found."));

            var content = await _fileStorage.OpenReadAsync(StorageArea.Attachments, attachment.StoredPath, cancellationToken);
            if (content is null)
                return Result.Failure<AttachmentDownload, AppError>(AppError.NotFound("Attachment file not found."));

            return Result.Success<AttachmentDownload, AppError>(
                new AttachmentDownload(attachment.FileName, attachment.ContentType, content));
        }
    }
}
