using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using HSoft.SurfllarSchool.Application.Models.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Classes
{
    public sealed record ListClassesQuery(
        DateOnly? From,
        DateOnly? To,
        string? Spot,
        Guid? MonitorId,
        bool IncludeDeleted,
        int Page,
        int PageSize) : IRequest<Result<PagedResponse<ClassResponse>, AppError>>;
}
