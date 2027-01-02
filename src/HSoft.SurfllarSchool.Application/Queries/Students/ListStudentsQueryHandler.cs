using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Common;
using HSoft.SurfllarSchool.Application.Models.Students;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    internal sealed class ListStudentsQueryHandler : IRequestHandler<ListStudentsQuery, Result<PagedResponse<StudentResponse>, AppError>>
    {
        private readonly IStudentRepository _studentRepository;

        public ListStudentsQueryHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async ValueTask<Result<PagedResponse<StudentResponse>, AppError>> Handle(
            ListStudentsQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _studentRepository.ListAsync(
                request.Email,
                request.Name,
                request.Level,
                request.Page,
                request.PageSize,
                cancellationToken);

            var response = items
                .Select(s => new StudentResponse(
                    s.Id,
                    s.Name,
                    s.Surnames,
                    MapPhoto(s.Id, s.Photo),
                    s.Email,
                    s.BirthDate,
                    s.Phone,
                    s.Level,
                    s.CreatedAt))
                .ToList();

            return Result.Success<PagedResponse<StudentResponse>, AppError>(
                new PagedResponse<StudentResponse>(response, request.Page, request.PageSize, totalCount));
        }

        private static string? MapPhoto(Guid studentId, string? photo) =>
            photo is null ? null : $"/api/students/{studentId}/photo";
    }
}
