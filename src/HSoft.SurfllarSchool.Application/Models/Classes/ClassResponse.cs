namespace HSoft.SurfllarSchool.Application.Models.Classes
{
    public sealed record ClassResponse(
        Guid Id,
        DateTime ScheduledAt,
        string Spot,
        decimal Price,
        Guid MonitorId,
        DateTime CreatedAt,
        Guid CreatedByMonitorId,
        DateTime? DeletedAt,
        Guid? DeletedByMonitorId);
}
