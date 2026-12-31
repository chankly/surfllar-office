using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    public sealed record DeleteMonitorPhotoCommand(Guid MonitorId) : IRequest<Result<Guid, AppError>>;
}
