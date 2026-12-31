using HSoft.SurfllarSchool.Application.Repositories;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class MonitorRepository(MyCompanyDbContext dbContext) : BaseRepository<Monitor>(dbContext), IMonitorRepository
    {
        public Task<Monitor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Monitors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Monitors.AsNoTracking().AnyAsync(x => x.Id == id, cancellationToken);

        public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
            _dbContext.Monitors.IgnoreQueryFilters().AsNoTracking().AnyAsync(cancellationToken);

        public Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken cancellationToken = default)
        {
            var normalized = Monitor.NormalizeEmail(email);

            return _dbContext.Monitors
                .IgnoreQueryFilters()
                .AsNoTracking()
                .AnyAsync(x => x.Email == normalized && (excludeId == null || x.Id != excludeId), cancellationToken);
        }

        public async Task<(IReadOnlyList<Monitor> Items, int TotalCount)> ListAsync(
            string? email,
            string? name,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Monitors.AsNoTracking().AsQueryable();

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

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public Task<bool> HasBlockingClassAsync(Guid monitorId, DateTime nowUtc, CancellationToken cancellationToken = default) =>
            _dbContext.SurfClasses
                .AsNoTracking()
                .AnyAsync(c => c.MonitorId == monitorId && c.ScheduledAt.AddHours(3) >= nowUtc, cancellationToken);
    }
}
