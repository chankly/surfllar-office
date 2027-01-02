using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Students
{
    internal sealed class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Result<Guid, AppError>>
    {
        private readonly IStudentRepository _studentRepository;

        public CreateStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var data = request.Student;
            var email = Student.NormalizeEmail(data.Email);

            if (await _studentRepository.EmailExistsAsync(email, null, cancellationToken))
                return Result.Failure<Guid, AppError>(AppError.Conflict("A student with the specified email already exists."));

            var student = Student.Create(
                Guid.NewGuid(),
                data.Name,
                data.Surnames,
                null,
                email,
                data.BirthDate,
                data.Phone,
                data.Level!.Value,
                DateTime.UtcNow);

            await _studentRepository.Add(student);

            return Result.Success<Guid, AppError>(student.Id);
        }
    }
}
