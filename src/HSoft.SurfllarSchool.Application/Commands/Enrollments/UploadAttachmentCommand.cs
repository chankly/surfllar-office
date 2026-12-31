using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Enrollments
{
    public sealed record UploadAttachmentCommand(
        Guid EnrollmentId,
        string FileName,
        string ContentType,
        long SizeBytes,
        Stream Content) : IRequest<Result<AttachmentResponse, AppError>>;
}
