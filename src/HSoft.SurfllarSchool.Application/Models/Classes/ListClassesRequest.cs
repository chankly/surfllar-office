namespace HSoft.SurfllarSchool.Application.Models.Classes
{
    public sealed record ListClassesRequest
    {
        public DateOnly? From { get; init; }
        public DateOnly? To { get; init; }
        public string? Spot { get; init; }
        public Guid? MonitorId { get; init; }
        public bool IncludeDeleted { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;
    }
}
