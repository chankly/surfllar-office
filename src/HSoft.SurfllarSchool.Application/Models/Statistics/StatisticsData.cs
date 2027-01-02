using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Statistics
{
    public sealed record StatisticsClassData(
        Guid ClassId,
        DateTime ScheduledAt,
        string Spot,
        decimal Price,
        Guid MonitorId,
        string MonitorName);

    public sealed record StatisticsEnrollmentData(Guid ClassId, Guid StudentId, EnrollmentStatus Status);

    public sealed record StatisticsExpenseData(DateOnly ExpenseDate, decimal Amount);
}
