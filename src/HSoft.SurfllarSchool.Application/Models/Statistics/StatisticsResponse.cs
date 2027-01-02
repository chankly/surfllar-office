namespace HSoft.SurfllarSchool.Application.Models.Statistics
{
    public sealed record StatisticsResponse(
        DateOnly From,
        DateOnly To,
        string Granularity,
        StatisticsSummary Summary,
        IReadOnlyList<StatisticsSeriesPoint> Series,
        StatisticsEnrollmentStatuses EnrollmentStatuses,
        StatisticsStudentRepeat StudentRepeat,
        IReadOnlyList<StatisticsIncomeByMonitor> IncomeByMonitor,
        IReadOnlyList<StatisticsIncomeBySpot> IncomeBySpot);

    public sealed record StatisticsSummary(
        decimal Income,
        decimal Expenses,
        decimal Profit,
        int TotalEnrollments,
        int CancelledEnrollments,
        decimal CancellationRate,
        int ActiveStudents,
        int RepeatingStudents,
        decimal RepeatRate);

    public sealed record StatisticsSeriesPoint(
        DateOnly PeriodStart,
        decimal Income,
        decimal Expenses,
        decimal Profit);

    public sealed record StatisticsEnrollmentStatuses(
        int Reserved,
        int CompletedAndPaid,
        int CompletedPendingPayment,
        int PaidPendingCompletion,
        int Cancelled);

    public sealed record StatisticsStudentRepeat(int Repeating, int New);

    public sealed record StatisticsIncomeByMonitor(Guid MonitorId, string MonitorName, decimal Income);

    public sealed record StatisticsIncomeBySpot(string Spot, decimal Income);
}
