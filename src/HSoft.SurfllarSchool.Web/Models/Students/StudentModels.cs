namespace HSoft.SurfllarSchool.Web.Models.Students
{
    public sealed record StudentDto(
        Guid Id,
        string Name,
        string? Surnames,
        string? Photo,
        string Email,
        DateOnly BirthDate,
        string? Phone,
        string Level,
        DateTime CreatedAt);

    public sealed record CreateStudentRequest(string Name, string? Surnames, string Email, DateOnly BirthDate, string? Phone, string Level);

    public sealed record UpdateStudentRequest(string Name, string? Surnames, string Email, DateOnly BirthDate, string? Phone, string Level);
}
