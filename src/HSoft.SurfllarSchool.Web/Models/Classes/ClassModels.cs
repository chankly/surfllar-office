namespace HSoft.SurfllarSchool.Web.Models.Classes
{
    public sealed record ClassDto(
        Guid Id,
        DateTime ScheduledAt,
        string Spot,
        Guid MonitorId,
        DateTime CreatedAt,
        Guid CreatedByMonitorId,
        DateTime? DeletedAt,
        Guid? DeletedByMonitorId);

    public sealed record CreateClassRequest(DateTime ScheduledAt, string Spot, Guid MonitorId);
}
