using HSoft.SurfllarSchool.Application.Models.Statistics;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface IStatisticsRepository
    {
        Task<IReadOnlyList<StatisticsClassData>> GetClassesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StatisticsEnrollmentData>> GetEnrollmentsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StatisticsExpenseData>> GetExpensesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    }
}
