namespace HSoft.SurfllarSchool.Application.Models.Monitors
{
    public sealed record ListMonitorsRequest
    {
        public string? Email { get; init; }
        public string? Name { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;
    }
}
