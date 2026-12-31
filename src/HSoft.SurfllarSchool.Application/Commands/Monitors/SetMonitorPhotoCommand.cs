using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Monitors
{
    public sealed record SetMonitorPhotoCommand(
        Guid MonitorId,
        string FileName,
        string ContentType,
        long SizeBytes,
        Stream Content) : IRequest<Result<Guid, AppError>>;
}
