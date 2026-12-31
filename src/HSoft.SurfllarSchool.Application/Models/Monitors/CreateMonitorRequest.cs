namespace HSoft.SurfllarSchool.Application.Models.Monitors
{
    public sealed record CreateMonitorRequest
    {
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string? Photo { get; init; }
        public string? Phone { get; init; }
    }
}
