namespace HSoft.SurfllarSchool.Application.Models.Classes
{
    public sealed record CreateClassRequest
    {
        public DateTime ScheduledAt { get; init; }
        public string Spot { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public Guid MonitorId { get; init; }
    }
}
