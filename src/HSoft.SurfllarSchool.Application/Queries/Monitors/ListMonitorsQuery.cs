using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Common;
using HSoft.SurfllarSchool.Application.Models.Monitors;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Monitors
{
    public sealed record ListMonitorsQuery(
        string? Email,
        string? Name,
        int Page,
        int PageSize) : IRequest<Result<PagedResponse<MonitorResponse>, AppError>>;
}
