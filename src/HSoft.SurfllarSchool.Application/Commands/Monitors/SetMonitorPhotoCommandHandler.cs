using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    internal sealed class SetMonitorPhotoCommandHandler : IRequestHandler<SetMonitorPhotoCommand, Result<Guid, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;
        private readonly IFileStorage _fileStorage;
        private readonly StorageOptions _storageOptions;

        public SetMonitorPhotoCommandHandler(
            IMonitorRepository monitorRepository,
            IFileStorage fileStorage,
            IOptions<ApplicationOptions> applicationOptions)
        {
            _monitorRepository = monitorRepository;
            _fileStorage = fileStorage;
            _storageOptions = applicationOptions.Value.StorageOptions;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(SetMonitorPhotoCommand request, CancellationToken cancellationToken)
        {
            var monitor = await _monitorRepository.GetByIdAsync(request.MonitorId, cancellationToken);
            if (monitor is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Monitor not found."));

            var validationError = PhotoFileRules.Validate(request.SizeBytes, request.ContentType, _storageOptions);
            if (validationError is not null)
                return Result.Failure<Guid, AppError>(validationError);

            var extension = PhotoFileRules.ResolveExtension(request.ContentType, request.FileName);
            var storedPath = await _fileStorage.SaveAsync(StorageArea.MonitorPhotos, extension, request.Content, cancellationToken);
            var previousPhoto = monitor.Photo;

            try
            {
                monitor.SetPhoto(storedPath);
                await _monitorRepository.Update(monitor);
            }
            catch
            {
                await _fileStorage.DeleteAsync(StorageArea.MonitorPhotos, storedPath, CancellationToken.None);
                throw;
            }

            if (!string.IsNullOrWhiteSpace(previousPhoto) && !string.Equals(previousPhoto, storedPath, StringComparison.Ordinal))
                await _fileStorage.DeleteAsync(StorageArea.MonitorPhotos, previousPhoto, cancellationToken);

            return Result.Success<Guid, AppError>(monitor.Id);
        }
    }
}
