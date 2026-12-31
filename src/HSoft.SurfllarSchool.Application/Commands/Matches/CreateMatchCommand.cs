using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Models.Matches;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Matches
{
    public sealed record CreateMatchCommand(CreateMatchRequest Match) : IRequest<Result<Guid>>;
}
