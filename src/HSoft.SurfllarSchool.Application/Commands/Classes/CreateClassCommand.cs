using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Classes;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    public sealed record CreateClassCommand(CreateClassRequest Class) : IRequest<Result<Guid, AppError>>;
}
