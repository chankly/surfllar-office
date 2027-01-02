namespace HSoft.SurfllarSchool.Web.Models.Statistics
{
    public sealed record StatisticsResponse(
        DateOnly From,
        DateOnly To,
        string Granularity,
        StatisticsSummaryDto Summary,
        List<StatisticsSeriesPointDto> Series,
        StatisticsEnrollmentStatusesDto EnrollmentStatuses,
        StatisticsStudentRepeatDto StudentRepeat,
        List<StatisticsIncomeByMonitorDto> IncomeByMonitor,
        List<StatisticsIncomeBySpotDto> IncomeBySpot);

    public sealed record StatisticsSummaryDto(
        decimal Income,
        decimal Expenses,
        decimal Profit,
        int TotalEnrollments,
        int CancelledEnrollments,
        decimal CancellationRate,
        int ActiveStudents,
        int RepeatingStudents,
        decimal RepeatRate);

    public sealed record StatisticsSeriesPointDto(
        DateOnly PeriodStart,
        decimal Income,
        decimal Expenses,
        decimal Profit);

    public sealed record StatisticsEnrollmentStatusesDto(
        int Reserved,
        int CompletedAndPaid,
        int CompletedPendingPayment,
        int PaidPendingCompletion,
        int Cancelled);

    public sealed record StatisticsStudentRepeatDto(int Repeating, int New);

    public sealed record StatisticsIncomeByMonitorDto(Guid MonitorId, string MonitorName, decimal Income);

    public sealed record StatisticsIncomeBySpotDto(string Spot, decimal Income);
}
