namespace HSoft.SurfllarSchool.Application.Models.Statistics
{
    public sealed record GetStatisticsRequest
    {
        public DateOnly? From { get; init; }
        public DateOnly? To { get; init; }
    }
}
