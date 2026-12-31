using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Common;
using HSoft.SurfllarSchool.Application.Models.Students;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    public sealed record ListStudentsQuery(
        string? Email,
        string? Name,
        int Page,
        int PageSize) : IRequest<Result<PagedResponse<StudentResponse>, AppError>>;
}
