using HSoft.SurfllarSchool.Application.Models.Statistics;
using HSoft.SurfllarSchool.Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class StatisticsRepository(MyCompanyDbContext dbContext) : IStatisticsRepository
    {
        public async Task<IReadOnlyList<StatisticsClassData>> GetClassesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        {
            var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var toExclusiveUtc = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var classes = await dbContext.SurfClasses
                .AsNoTracking()
                .Where(x => x.ScheduledAt >= fromUtc && x.ScheduledAt < toExclusiveUtc)
                .Select(x => new { x.Id, x.ScheduledAt, x.Spot, x.Price, x.MonitorId })
                .ToListAsync(cancellationToken);

            var monitorIds = classes.Select(x => x.MonitorId).Distinct().ToList();
            var monitorNames = await dbContext.Monitors
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(x => monitorIds.Contains(x.Id))
                .Select(x => new { x.Id, x.Name })
                .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);

            return classes
                .Select(x => new StatisticsClassData(
                    x.Id,
                    x.ScheduledAt,
                    x.Spot,
                    x.Price,
                    x.MonitorId,
                    monitorNames.TryGetValue(x.MonitorId, out var name) ? name : "-"))
                .ToList();
        }

        public async Task<IReadOnlyList<StatisticsEnrollmentData>> GetEnrollmentsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken cancellationToken = default)
        {
            if (classIds.Count == 0)
                return [];

            return await dbContext.Enrollments
                .AsNoTracking()
                .Where(x => classIds.Contains(x.SurfClassId))
                .Select(x => new StatisticsEnrollmentData(x.SurfClassId, x.StudentId, x.Status))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<StatisticsExpenseData>> GetExpensesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        {
            return await dbContext.Expenses
                .AsNoTracking()
                .Where(x => x.ExpenseDate >= from && x.ExpenseDate <= to)
                .Select(x => new StatisticsExpenseData(x.ExpenseDate, x.Amount))
                .ToListAsync(cancellationToken);
        }
    }
}
