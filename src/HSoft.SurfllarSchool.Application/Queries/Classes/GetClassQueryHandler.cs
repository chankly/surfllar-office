using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Enumerations;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Classes
{
    internal sealed class GetClassQueryHandler : IRequestHandler<GetClassQuery, Result<ClassDetailResponse, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public GetClassQueryHandler(
            ISurfClassRepository surfClassRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            _surfClassRepository = surfClassRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async ValueTask<Result<ClassDetailResponse, AppError>> Handle(GetClassQuery request, CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdReadOnlyAsync(request.ClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<ClassDetailResponse, AppError>(AppError.NotFound("Class not found."));

            var enrollments = await _enrollmentRepository.GetByClassAsync(surfClass.Id, cancellationToken);
            var paidEnrollments = enrollments.Count(e =>
                e.Status is EnrollmentStatus.CompletedAndPaid or EnrollmentStatus.PaidPendingCompletion);

            var response = new ClassDetailResponse(
                surfClass.Id,
                surfClass.ScheduledAt,
                surfClass.Spot,
                surfClass.Price,
                surfClass.Price * paidEnrollments,
                surfClass.MonitorId,
                surfClass.CreatedAt,
                surfClass.CreatedByMonitorId,
                surfClass.DeletedAt,
                surfClass.DeletedByMonitorId);

            return Result.Success<ClassDetailResponse, AppError>(response);
        }
    }
}
