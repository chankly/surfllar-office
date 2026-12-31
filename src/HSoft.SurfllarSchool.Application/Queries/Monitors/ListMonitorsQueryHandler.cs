using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Common;
using HSoft.SurfllarSchool.Application.Models.Monitors;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Monitors
{
    internal sealed class ListMonitorsQueryHandler : IRequestHandler<ListMonitorsQuery, Result<PagedResponse<MonitorResponse>, AppError>>
    {
        private readonly IMonitorRepository _monitorRepository;

        public ListMonitorsQueryHandler(IMonitorRepository monitorRepository)
        {
            _monitorRepository = monitorRepository;
        }

        public async ValueTask<Result<PagedResponse<MonitorResponse>, AppError>> Handle(
            ListMonitorsQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _monitorRepository.ListAsync(
                request.Email,
                request.Name,
                request.Page,
                request.PageSize,
                cancellationToken);

            var response = items
                .Select(m => new MonitorResponse(
                    m.Id,
                    m.Name,
                    m.Email,
                    MapPhoto(m.Id, m.Photo),
                    m.Phone,
                    m.CreatedAt,
                    m.CreatedByMonitorId))
                .ToList();

            return Result.Success<PagedResponse<MonitorResponse>, AppError>(
                new PagedResponse<MonitorResponse>(response, request.Page, request.PageSize, totalCount));
        }

        private static string? MapPhoto(Guid monitorId, string? photo) =>
            photo is null ? null : $"/api/monitors/{monitorId}/photo";
    }
}
