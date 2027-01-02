using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Students
{
    public sealed record StudentResponse(
        Guid Id,
        string Name,
        string? Surnames,
        string? Photo,
        string Email,
        DateOnly BirthDate,
        string? Phone,
        StudentLevel Level,
        DateTime CreatedAt);
}
