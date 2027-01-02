namespace HSoft.SurfllarSchool.Web.Models.Classes
{
    public sealed record ClassDto(
        Guid Id,
        DateTime ScheduledAt,
        string Spot,
        decimal Price,
        Guid MonitorId,
        DateTime CreatedAt,
        Guid CreatedByMonitorId,
        DateTime? DeletedAt,
        Guid? DeletedByMonitorId,
        decimal Income = 0);

    public sealed record CreateClassRequest(DateTime ScheduledAt, string Spot, decimal Price, Guid MonitorId);

    public sealed record UpdateClassPriceRequest(decimal Price);
}
