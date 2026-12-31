using FluentValidation;
using HSoft.SurfllarSchool.Application.Commands.Classes;
using HSoft.SurfllarSchool.Application.Repositories;

namespace HSoft.SurfllarSchool.Application.Validators.Commands
{
    public sealed class CreateClassCommandValidator : AbstractValidator<CreateClassCommand>
    {
        private readonly IMonitorRepository _monitorRepository;

        public CreateClassCommandValidator(IMonitorRepository monitorRepository)
        {
            _monitorRepository = monitorRepository;

            RuleFor(x => x.Class.MonitorId)
                .MustAsync(BeActiveMonitorAsync)
                .WithMessage("The assigned monitor does not exist or is deleted.");
        }

        private async Task<bool> BeActiveMonitorAsync(Guid monitorId, CancellationToken cancellationToken) =>
            await _monitorRepository.GetByIdReadOnly(monitorId, cancellationToken) is not null;
    }
}
