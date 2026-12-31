using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    internal sealed class DeleteStudentPhotoCommandHandler : IRequestHandler<DeleteStudentPhotoCommand, Result<Guid, AppError>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IFileStorage _fileStorage;

        public DeleteStudentPhotoCommandHandler(IStudentRepository studentRepository, IFileStorage fileStorage)
        {
            _studentRepository = studentRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteStudentPhotoCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Student not found."));

            if (string.IsNullOrWhiteSpace(student.Photo))
                return Result.Failure<Guid, AppError>(AppError.NotFound("Photo not found."));

            var photo = student.Photo;
            student.SetPhoto(null);
            await _studentRepository.Update(student);
            await _fileStorage.DeleteAsync(StorageArea.StudentPhotos, photo, cancellationToken);

            return Result.Success<Guid, AppError>(student.Id);
        }
    }
}
