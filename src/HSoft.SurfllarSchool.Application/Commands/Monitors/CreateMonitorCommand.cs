using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Monitors;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    public sealed record CreateMonitorCommand(CreateMonitorRequest Monitor) : IRequest<Result<Guid, AppError>>;
}
