using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class EnrollmentRepository(MyCompanyDbContext dbContext) : BaseRepository<Enrollment>(dbContext), IEnrollmentRepository
    {
        public Task<Enrollment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Enrollments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<Enrollment?> GetWithAttachmentsAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Enrollments
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<Enrollment?> GetByAttachmentIdAsync(Guid attachmentId, CancellationToken cancellationToken = default) =>
            _dbContext.Enrollments
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(x => x.Attachments.Any(a => a.Id == attachmentId), cancellationToken);

        public Task<bool> ExistsAsync(Guid surfClassId, Guid studentId, CancellationToken cancellationToken = default) =>
            _dbContext.Enrollments
                .AsNoTracking()
                .AnyAsync(x => x.SurfClassId == surfClassId && x.StudentId == studentId, cancellationToken);

        public Task<bool> ExistsForClassAsync(Guid surfClassId, CancellationToken cancellationToken = default) =>
            _dbContext.Enrollments
                .AsNoTracking()
                .AnyAsync(x => x.SurfClassId == surfClassId, cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetByClassAsync(Guid surfClassId, CancellationToken cancellationToken = default) =>
            await _dbContext.Enrollments
                .AsNoTracking()
                .Include(x => x.Student)
                .Include(x => x.Attachments)
                .Where(x => x.SurfClassId == surfClassId)
                .OrderBy(x => x.Student.Name)
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetByStudentAsync(Guid studentId, CancellationToken cancellationToken = default) =>
            await _dbContext.Enrollments
                .AsNoTracking()
                .Include(x => x.SurfClass)
                .Include(x => x.Attachments)
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.SurfClass.ScheduledAt)
                .ToListAsync(cancellationToken);
    }
}
