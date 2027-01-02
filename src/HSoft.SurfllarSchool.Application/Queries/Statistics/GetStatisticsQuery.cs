using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Statistics;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Statistics
{
    public sealed record GetStatisticsQuery(DateOnly From, DateOnly To) : IRequest<Result<StatisticsResponse, AppError>>;
}
