using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    public sealed record UpdateEnrollmentStatusCommand(Guid EnrollmentId, UpdateEnrollmentStatusRequest Status)
        : IRequest<Result<Guid, AppError>>;
}
