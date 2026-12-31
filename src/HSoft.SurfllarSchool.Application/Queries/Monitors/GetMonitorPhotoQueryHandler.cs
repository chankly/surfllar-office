using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Photos;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Monitors
{
    internal sealed class GetMonitorPhotoQueryHandler : IRequestHandler<GetMonitorPhotoQuery, Result<PhotoDownload, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;
        private readonly IFileStorage _fileStorage;

        public GetMonitorPhotoQueryHandler(IMonitorRepository monitorRepository, IFileStorage fileStorage)
        {
            _monitorRepository = monitorRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<PhotoDownload, AppError>> Handle(GetMonitorPhotoQuery request, CancellationToken cancellationToken)
        {
            var monitor = await _monitorRepository.GetByIdReadOnly(request.MonitorId, cancellationToken);
            if (monitor is null)
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Monitor not found."));

            if (string.IsNullOrWhiteSpace(monitor.Photo))
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Photo not found."));

            var content = await _fileStorage.OpenReadAsync(StorageArea.MonitorPhotos, monitor.Photo, cancellationToken);
            if (content is null)
                return Result.Failure<PhotoDownload, AppError>(AppError.NotFound("Photo file not found."));

            return Result.Success<PhotoDownload, AppError>(
                new PhotoDownload(PhotoFileRules.GetContentType(monitor.Photo), content));
        }
    }
}
