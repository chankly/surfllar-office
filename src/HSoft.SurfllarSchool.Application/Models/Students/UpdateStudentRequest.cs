namespace HSoft.SurfllarSchool.Application.Models.Students
{
    public sealed record UpdateStudentRequest
    {
        public string Name { get; init; } = string.Empty;
        public string? Surnames { get; init; }
        public string? Photo { get; init; }
        public string Email { get; init; } = string.Empty;
        public DateOnly BirthDate { get; init; }
        public string? Phone { get; init; }
    }
}
