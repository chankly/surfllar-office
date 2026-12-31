using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Students;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    public sealed record GetStudentQuery(Guid StudentId) : IRequest<Result<StudentResponse, AppError>>;
}
