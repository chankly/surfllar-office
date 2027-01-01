using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record StudentEnrollmentResponse(
        Guid EnrollmentId,
        Guid SurfClassId,
        DateTime ScheduledAt,
        string Spot,
        EnrollmentStatus Status,
        string? Comment,
        IReadOnlyList<AttachmentResponse> Attachments);
}
