using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Photos;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Monitors
{
    public sealed record GetMonitorPhotoQuery(Guid MonitorId) : IRequest<Result<PhotoDownload, AppError>>;
}
