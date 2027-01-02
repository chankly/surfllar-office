using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using HSoft.SurfllarSchool.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class StudentRepository(MyCompanyDbContext dbContext) : BaseRepository<Student>(dbContext), IStudentRepository
    {
        public Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Students.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken cancellationToken = default)
        {
            var normalized = Student.NormalizeEmail(email);

            return _dbContext.Students
                .AsNoTracking()
                .AnyAsync(x => x.Email == normalized && (excludeId == null || x.Id != excludeId), cancellationToken);
        }

        public async Task<(IReadOnlyList<Student> Items, int TotalCount)> ListAsync(
            string? email,
            string? name,
            StudentLevel? level,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Students.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
            {
                var term = email.Trim().ToLowerInvariant();
                query = query.Where(x => x.Email.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                var term = name.Trim().ToLowerInvariant();
                query = query.Where(x => x.Name.ToLower().Contains(term));
            }

            if (level.HasValue)
                query = query.Where(x => x.Level == level.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
