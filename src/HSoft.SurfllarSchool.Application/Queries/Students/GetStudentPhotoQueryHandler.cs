using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Photos;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    internal sealed class GetStudentPhotoQueryHandler : IRequestHandler<GetStudentPhotoQuery, Result<PhotoDownload, AppError>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IFileStorage _fileStorage;

        public GetStudentPhotoQueryHandler(IStudentRepository studentRepository, IFileStorage fileStorage)
        {
            _studentRepository = studentRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<PhotoDownload, AppError>> Handle(GetStudentPhotoQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdReadOnly(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Student not found."));

            if (string.IsNullOrWhiteSpace(student.Photo))
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Photo not found."));

            var content = await _fileStorage.OpenReadAsync(StorageArea.StudentPhotos, student.Photo, cancellationToken);
            if (content is null)
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Photo file not found."));

            return Result.Success<PhotoDownload, AppError>(
                new PhotoDownload(PhotoFileRules.GetContentType(student.Photo), content));
        }
    }
}
