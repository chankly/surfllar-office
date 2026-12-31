using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    internal sealed class DeleteMonitorPhotoCommandHandler : IRequestHandler<DeleteMonitorPhotoCommand, Result<Guid, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;
        private readonly IFileStorage _fileStorage;

        public DeleteMonitorPhotoCommandHandler(IMonitorRepository monitorRepository, IFileStorage fileStorage)
        {
            _monitorRepository = monitorRepository;
            _fileStorage = fileStorage;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteMonitorPhotoCommand request, CancellationToken cancellationToken)
        {
            var monitor = await _monitorRepository.GetByIdAsync(request.MonitorId, cancellationToken);
            if (monitor is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Monitor not found."));

            if (string.IsNullOrWhiteSpace(monitor.Photo))
                return Result.Failure<Guid, AppError>(AppError.NotFound("Photo not found."));

            var photo = monitor.Photo;
            monitor.SetPhoto(null);
            await _monitorRepository.Update(monitor);
            await _fileStorage.DeleteAsync(StorageArea.MonitorPhotos, photo, cancellationToken);

            return Result.Success<Guid, AppError>(monitor.Id);
        }
    }
}
