using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface IEnrollmentRepository : IBaseRepository<Enrollment>
    {
        Task<Enrollment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Enrollment?> GetWithAttachmentsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Enrollment?> GetByAttachmentIdAsync(Guid attachmentId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid surfClassId, Guid studentId, CancellationToken cancellationToken = default);
        Task<bool> ExistsForClassAsync(Guid surfClassId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetByClassAsync(Guid surfClassId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetByStudentAsync(Guid studentId, CancellationToken cancellationToken = default);
    }
}
