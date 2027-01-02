using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    internal sealed class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, Result<Guid, AppError>>
    {
        private readonly IStudentRepository _studentRepository;

        public UpdateStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
            if (student is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Student not found."));

            var data = request.Student;
            var email = Student.NormalizeEmail(data.Email);

            if (await _studentRepository.EmailExistsAsync(email, student.Id, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("A student with the specified email already exists."));

            student.Update(data.Name, data.Surnames, email, data.BirthDate, data.Phone, data.Level!.Value);
            await _studentRepository.Update(student);

            return Result.Success<Guid, AppError>(student.Id);
        }
    }
}
