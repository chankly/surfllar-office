using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Students;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Students
{
    internal sealed class GetStudentQueryHandler : IRequestHandler<GetStudentQuery, Result<StudentResponse, AppError>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentQueryHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async ValueTask<Result<StudentResponse, AppError>> Handle(GetStudentQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdReadOnly(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<StudentResponse, AppError>(AppError.NotFound("Student not found."));

            var response = new StudentResponse(
                student.Id,
                student.Name,
                student.Surnames,
                MapPhoto(student.Id, student.Photo),
                student.Email,
                student.BirthDate,
                student.Phone,
                student.Level,
                student.CreatedAt);

            return Result.Success<StudentResponse, AppError>(response);
        }

        private static string? MapPhoto(Guid studentId, string? photo) =>
            photo is null ? null : $"/api/students/{studentId}/photo";
    }
}
