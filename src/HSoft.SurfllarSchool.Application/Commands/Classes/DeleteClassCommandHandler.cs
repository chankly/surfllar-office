using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    internal sealed class DeleteClassCommandHandler : IRequestHandler<DeleteClassCommand, Result<Guid, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly ICurrentUserService _currentUserService;

        public DeleteClassCommandHandler(
            ISurfClassRepository surfClassRepository,
            IEnrollmentRepository enrollmentRepository,
            ICurrentUserService currentUserService)
        {
            _surfClassRepository = surfClassRepository;
            _enrollmentRepository = enrollmentRepository;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteClassCommand request, CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdAsync(request.ClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Class not found."));

            var deletedByMonitorId = _currentUserService.UserId;
            if (deletedByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            if (await _enrollmentRepository.ExistsForClassAsync(surfClass.Id, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("Cannot delete a class that has enrollments."));

            surfClass.MarkAsDeleted(deletedByMonitorId.Value, DateTime.UtcNow);
            await _surfClassRepository.Update(surfClass);

            return Result.Success<Guid, AppError>(surfClass.Id);
        }
    }
}
