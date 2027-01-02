using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Classes
{
    public sealed record GetClassQuery(Guid ClassId) : IRequest<Result<ClassDetailResponse, AppError>>;
}
