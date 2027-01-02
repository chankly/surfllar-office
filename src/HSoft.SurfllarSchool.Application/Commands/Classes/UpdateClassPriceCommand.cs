using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    public sealed record UpdateClassPriceCommand(Guid ClassId, decimal Price) : IRequest<Result<Guid, AppError>>;
}
