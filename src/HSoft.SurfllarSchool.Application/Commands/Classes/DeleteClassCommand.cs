using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    public sealed record DeleteClassCommand(Guid ClassId) : IRequest<Result<Guid, AppError>>;
}
