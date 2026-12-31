using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    internal sealed class DeleteAttachmentCommandHandler : IRequestHandler<DeleteAttachmentCommand, Result<Guid, AppError>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IFileStorage _fileStorage;

        public DeleteAttachmentCommandHandler(IEnrollmentRepository enrollmentRepository, IFileStorage fileStorage)
        {
            _enrollmentRepository = enrollmentRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
        {
            var enrollment = await _enrollmentRepository.GetByAttachmentIdAsync(request.AttachmentId, cancellationToken);
            var attachment = enrollment?.Attachments.FirstOrDefault(a => a.Id == request.AttachmentId);
            if (enrollment is null || attachment is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Attachment not found."));

            enrollment.RemoveAttachment(attachment);
            await _enrollmentRepository.Save(enrollment);
            await _fileStorage.DeleteAsync(StorageArea.Attachments, attachment.StoredPath, cancellationToken);

            return Result.Success<Guid, AppError>(attachment.Id);
        }
    }
}
