namespace HSoft.SurfllarSchool.Application.Models.Classes
{
    public sealed record ClassDetailResponse(
        Guid Id,
        DateTime ScheduledAt,
        string Spot,
        decimal Price,
        decimal Income,
        Guid MonitorId,
        DateTime CreatedAt,
        Guid CreatedByMonitorId,
        DateTime? DeletedAt,
        Guid? DeletedByMonitorId);
}
