using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class SurfClassRepository(MyCompanyDbContext dbContext) : BaseRepository<SurfClass>(dbContext), ISurfClassRepository
    {
        public Task<SurfClass?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.SurfClasses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<SurfClass?> GetByIdReadOnlyAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.SurfClasses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<bool> SlotExistsAsync(Guid monitorId, DateTime scheduledAtUtc, CancellationToken cancellationToken = default) =>
            _dbContext.SurfClasses
                .AsNoTracking()
                .AnyAsync(c => c.MonitorId == monitorId && c.ScheduledAt == scheduledAtUtc, cancellationToken);

        public async Task<(IReadOnlyList<SurfClass> Items, int TotalCount)> ListAsync(
            DateOnly? from,
            DateOnly? to,
            string? spot,
            Guid? monitorId,
            bool includeDeleted,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            IQueryable<SurfClass> query = includeDeleted
                ? _dbContext.SurfClasses.IgnoreQueryFilters().AsNoTracking()
                : _dbContext.SurfClasses.AsNoTracking();

            if (from.HasValue)
            {
                var start = from.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                query = query.Where(x => x.ScheduledAt >= start);
            }

            if (to.HasValue)
            {
                var endExclusive = to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                query = query.Where(x => x.ScheduledAt < endExclusive);
            }

            if (!string.IsNullOrWhiteSpace(spot))
            {
                var term = spot.Trim().ToLowerInvariant();
                query = query.Where(x => x.Spot.ToLower().Contains(term));
            }

            if (monitorId.HasValue)
                query = query.Where(x => x.MonitorId == monitorId.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(x => x.ScheduledAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
