using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Enrollments
{
    public sealed record DownloadAttachmentQuery(Guid AttachmentId) : IRequest<Result<AttachmentDownload, AppError>>;
}
