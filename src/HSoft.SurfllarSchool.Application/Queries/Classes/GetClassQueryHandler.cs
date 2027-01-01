using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Classes
{
    internal sealed class GetClassQueryHandler : IRequestHandler<GetClassQuery, Result<ClassResponse, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;

        public GetClassQueryHandler(ISurfClassRepository surfClassRepository)
        {
            _surfClassRepository = surfClassRepository;
        }

        public async ValueTask<Result<ClassResponse, AppError>> Handle(GetClassQuery request, CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdReadOnlyAsync(request.ClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<ClassResponse, AppError>(AppError.NotFound("Class not found."));

            var response = new ClassResponse(
                surfClass.Id,
                surfClass.ScheduledAt,
                surfClass.Spot,
                surfClass.MonitorId,
                surfClass.CreatedAt,
                surfClass.CreatedByMonitorId,
                surfClass.DeletedAt,
                surfClass.DeletedByMonitorId);

            return Result.Success<ClassResponse, AppError>(response);
        }
    }
}
