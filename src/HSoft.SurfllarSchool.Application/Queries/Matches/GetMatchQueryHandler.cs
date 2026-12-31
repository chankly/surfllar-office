using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Models.Matches;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Customers
{
    internal class GetMatchQueryHandler : IRequestHandler<GetMatchQuery, Result<MatchResponse>>
    {
        public ValueTask<Result<MatchResponse>> Handle(GetMatchQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
