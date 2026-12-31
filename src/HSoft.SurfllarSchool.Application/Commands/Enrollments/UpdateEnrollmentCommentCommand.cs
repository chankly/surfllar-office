using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    public sealed record UpdateEnrollmentCommentCommand(Guid EnrollmentId, UpdateEnrollmentCommentRequest Comment)
        : IRequest<Result<Guid, AppError>>;
}
