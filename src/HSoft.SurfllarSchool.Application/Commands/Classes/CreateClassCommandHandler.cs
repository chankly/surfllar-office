using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    internal sealed class CreateClassCommandHandler : IRequestHandler<CreateClassCommand, Result<Guid, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;
        private readonly ICurrentUserService _currentUserService;

        public CreateClassCommandHandler(
            ISurfClassRepository surfClassRepository,
            ICurrentUserService currentUserService)
        {
            _surfClassRepository = surfClassRepository;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(CreateClassCommand request, CancellationToken cancellationToken)
        {
            var data = request.Class;
            var scheduledAt = EnsureUtc(data.ScheduledAt);

            if (await _surfClassRepository.SlotExistsAsync(data.MonitorId, scheduledAt, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("A class already exists for this monitor at the specified time."));

            var createdByMonitorId = _currentUserService.UserId;
            if (createdByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            var surfClass = SurfClass.Create(
                Guid.NewGuid(),
                scheduledAt,
                data.Spot,
                data.Price,
                data.MonitorId,
                DateTime.UtcNow,
                createdByMonitorId.Value);

            await _surfClassRepository.Add(surfClass);

            return Result.Success<Guid, AppError>(surfClass.Id);
        }

        private static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
