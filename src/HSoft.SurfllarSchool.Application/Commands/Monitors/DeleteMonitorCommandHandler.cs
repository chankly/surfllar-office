using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    internal sealed class DeleteMonitorCommandHandler : IRequestHandler<DeleteMonitorCommand, Result<Guid, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;
        private readonly IMonitorAccountService _monitorAccountService;
        private readonly ICurrentUserService _currentUserService;

        public DeleteMonitorCommandHandler(
            IMonitorRepository monitorRepository,
            IMonitorAccountService monitorAccountService,
            ICurrentUserService currentUserService)
        {
            _monitorRepository = monitorRepository;
            _monitorAccountService = monitorAccountService;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteMonitorCommand request, CancellationToken cancellationToken)
        {
            var monitor = await _monitorRepository.GetByIdAsync(request.MonitorId, cancellationToken);
            if (monitor is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Monitor not found."));

            var deletedByMonitorId = _currentUserService.UserId;
            if (deletedByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            var now = DateTime.UtcNow;
            if (await _monitorRepository.HasBlockingClassAsync(monitor.Id, now, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("Cannot delete a monitor with non-deleted classes scheduled within the next 3 hours."));

            monitor.MarkAsDeleted(deletedByMonitorId.Value, now);
            await _monitorRepository.Update(monitor);
            await _monitorAccountService.DisableAsync(monitor.Id, cancellationToken);

            return Result.Success<Guid, AppError>(monitor.Id);
        }
    }
}
