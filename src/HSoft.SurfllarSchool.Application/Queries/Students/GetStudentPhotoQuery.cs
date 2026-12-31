using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Photos;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    public sealed record GetStudentPhotoQuery(Guid StudentId) : IRequest<Result<PhotoDownload, AppError>>;
}
