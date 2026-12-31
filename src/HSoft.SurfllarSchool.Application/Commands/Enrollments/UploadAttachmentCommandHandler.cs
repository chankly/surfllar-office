using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using Mediator;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    internal sealed class UploadAttachmentCommandHandler : IRequestHandler<UploadAttachmentCommand, Result<AttachmentResponse, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IFileStorage _fileStorage;
        private readonly StorageOptions _storageOptions;

        public UploadAttachmentCommandHandler(
            IEnrollmentRepository enrollmentRepository,
            IFileStorage fileStorage,
            IOptions<ApplicationOptions> applicationOptions)
        {
            _enrollmentRepository = enrollmentRepository;
            _fileStorage = fileStorage;
            _storageOptions = applicationOptions.Value.StorageOptions;
        }

        public async ValueTask<Result<AttachmentResponse, AppError>> Handle(UploadAttachmentCommand request, CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetWithAttachmentsAsync(request.EnrollmentId, cancellationToken);
            if (enrollment is null)
                return Result.Failure<AttachmentResponse, AppError>(AppError.NotFound("Enrollment not found."));

            if (request.SizeBytes <= 0 || request.SizeBytes > _storageOptions.MaxFileSizeBytes)
                return Result.Failure<AttachmentResponse, AppError>(
                    AppError.BadRequest($"File size must be between 1 and {_storageOptions.MaxFileSizeBytes} bytes."));

            if (!IsAllowedContentType(request.ContentType))
                return Result.Failure<AttachmentResponse, AppError>(AppError.BadRequest("File content type is not allowed."));

            var fileName = Path.GetFileName(request.FileName);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "file";

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (extension.Length > 11 || extension.Any(c => !char.IsLetterOrDigit(c) && c != '.'))
                extension = string.Empty;

            var storedPath = await _fileStorage.SaveAsync(StorageArea.Attachments, extension, request.Content, cancellationToken);

            try
            {
                var attachment = enrollment.AddAttachment(
                    Guid.NewGuid(),
                    fileName,
                    storedPath,
                    request.ContentType,
                    request.SizeBytes,
                    DateTime.UtcNow);

                await _enrollmentRepository.Save(enrollment);

                return Result.Success<AttachmentResponse, AppError>(MapAttachment(attachment));
            }
            catch
            {
                await _fileStorage.DeleteAsync(StorageArea.Attachments, storedPath, CancellationToken.None);
                throw;
            }
        }

        private bool IsAllowedContentType(string contentType)
        {
            if (_storageOptions.AllowedContentTypes.Length > 0)
                return _storageOptions.AllowedContentTypes.Any(t => string.Equals(t, contentType, StringComparison.OrdinalIgnoreCase));

            return contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
                || contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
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
