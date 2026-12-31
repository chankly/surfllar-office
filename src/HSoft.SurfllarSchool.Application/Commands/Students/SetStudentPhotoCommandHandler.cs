using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    internal sealed class SetStudentPhotoCommandHandler : IRequestHandler<SetStudentPhotoCommand, Result<Guid, AppError>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IFileStorage _fileStorage;
        private readonly StorageOptions _storageOptions;

        public SetStudentPhotoCommandHandler(
            IStudentRepository studentRepository,
            IFileStorage fileStorage,
            IOptions<ApplicationOptions> applicationOptions)
        {
            _studentRepository = studentRepository;
            _fileStorage = fileStorage;
            _storageOptions = applicationOptions.Value.StorageOptions;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(SetStudentPhotoCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Student not found."));

            var validationError = PhotoFileRules.Validate(request.SizeBytes, request.ContentType, _storageOptions);
            if (validationError is not null)
                return Result.Failure<Guid, AppError>(validationError);

            var extension = PhotoFileRules.ResolveExtension(request.ContentType, request.FileName);
            var storedPath = await _fileStorage.SaveAsync(StorageArea.StudentPhotos, extension, request.Content, cancellationToken);
            var previousPhoto = student.Photo;

            try
            {
                student.SetPhoto(storedPath);
                await _studentRepository.Update(student);
            }
            catch
            {
                await _fileStorage.DeleteAsync(StorageArea.StudentPhotos, storedPath, CancellationToken.None);
                throw;
            }

            if (!string.IsNullOrWhiteSpace(previousPhoto) && !string.Equals(previousPhoto, storedPath, StringComparison.Ordinal))
                await _fileStorage.DeleteAsync(StorageArea.StudentPhotos, previousPhoto, cancellationToken);

            return Result.Success<Guid, AppError>(student.Id);
        }
    }
}
