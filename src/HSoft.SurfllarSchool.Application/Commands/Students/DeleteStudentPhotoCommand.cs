using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    public sealed record DeleteStudentPhotoCommand(Guid StudentId) : IRequest<Result<Guid, AppError>>;
}
