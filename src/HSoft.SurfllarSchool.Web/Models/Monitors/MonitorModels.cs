namespace HSoft.SurfllarSchool.Web.Models.Monitors
{
    public sealed record MonitorDto(
        Guid Id,
        string Name,
        string Email,
        string? Photo,
        string? Phone,
        DateTime CreatedAt,
        Guid? CreatedByMonitorId);

    public sealed record CreateMonitorRequest(string Name, string Email, string Password, string? Phone);
}
