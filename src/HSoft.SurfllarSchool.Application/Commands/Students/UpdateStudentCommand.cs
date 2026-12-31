using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Students;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    public sealed record UpdateStudentCommand(Guid StudentId, UpdateStudentRequest Student) : IRequest<Result<Guid, AppError>>;
}
