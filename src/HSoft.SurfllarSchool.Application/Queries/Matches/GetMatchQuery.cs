using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Models.Matches;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Customers
{
    public class GetMatchQuery(Guid matchId) : IRequest<Result<MatchResponse>>
    {

    }
}
