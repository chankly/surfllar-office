using HSoft.SurfllarSchool.Domain.Entities.Students;
using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface IStudentRepository : IBaseRepository<Student>
    {
        Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Student> Items, int TotalCount)> ListAsync(
            string? email,
            string? name,
            StudentLevel? level,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
