using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    public sealed record DeleteAttachmentCommand(Guid AttachmentId) : IRequest<Result<Guid, AppError>>;
}
