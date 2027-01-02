using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using HSoft.SurfllarSchool.Application.Models.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Classes
{
    internal sealed class ListClassesQueryHandler : IRequestHandler<ListClassesQuery, Result<PagedResponse<ClassResponse>, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;

        public ListClassesQueryHandler(ISurfClassRepository surfClassRepository)
        {
            _surfClassRepository = surfClassRepository;
        }

        public async ValueTask<Result<PagedResponse<ClassResponse>, AppError>> Handle(
            ListClassesQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _surfClassRepository.ListAsync(
                request.From,
                request.To,
                request.Spot,
                request.MonitorId,
                request.IncludeDeleted,
                request.Page,
                request.PageSize,
                cancellationToken);

            var response = items
                .Select(c => new ClassResponse(
                    c.Id,
                    c.ScheduledAt,
                    c.Spot,
                    c.Price,
                    c.MonitorId,
                    c.CreatedAt,
                    c.CreatedByMonitorId,
                    c.DeletedAt,
                    c.DeletedByMonitorId))
                .ToList();

            return Result.Success<PagedResponse<ClassResponse>, AppError>(
                new PagedResponse<ClassResponse>(response, request.Page, request.PageSize, totalCount));
        }
    }
}
