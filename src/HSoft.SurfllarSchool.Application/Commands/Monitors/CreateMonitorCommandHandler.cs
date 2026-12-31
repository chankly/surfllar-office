using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    internal sealed class CreateMonitorCommandHandler : IRequestHandler<CreateMonitorCommand, Result<Guid, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;
        private readonly IMonitorAccountService _monitorAccountService;
        private readonly ICurrentUserService _currentUserService;

        public CreateMonitorCommandHandler(
            IMonitorRepository monitorRepository,
            IMonitorAccountService monitorAccountService,
            ICurrentUserService currentUserService)
        {
            _monitorRepository = monitorRepository;
            _monitorAccountService = monitorAccountService;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(CreateMonitorCommand request, CancellationToken cancellationToken)
        {
            var data = request.Monitor;
            var email = Monitor.NormalizeEmail(data.Email);

            if (await _monitorRepository.EmailExistsAsync(email, null, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("A monitor with the specified email already exists."));

            var createdByMonitorId = _currentUserService.UserId;
            if (createdByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            var monitor = Monitor.Create(
                Guid.NewGuid(),
                data.Name,
                email,
                data.Photo,
                data.Phone,
                DateTime.UtcNow,
                createdByMonitorId);

            var accountResult = await _monitorAccountService.CreateAsync(monitor, data.Password, cancellationToken);
            if (accountResult.IsFailure)
                return Result.Failure<Guid, AppError>(AppError.BadRequest(accountResult.Error));

            return Result.Success<Guid, AppError>(monitor.Id);
        }
    }
}
