namespace HSoft.SurfllarSchool.Application.Models.Monitors
{
    public sealed record MonitorResponse(
        Guid Id,
        string Name,
        string Email,
        string? Photo,
        string? Phone,
        DateTime CreatedAt,
        Guid? CreatedByMonitorId);
}
