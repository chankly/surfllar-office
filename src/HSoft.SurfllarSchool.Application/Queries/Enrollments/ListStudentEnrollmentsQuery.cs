using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    public sealed record ListStudentEnrollmentsQuery(Guid StudentId)
        : IRequest<Result<IReadOnlyList<StudentEnrollmentResponse>, AppError>>;
}
