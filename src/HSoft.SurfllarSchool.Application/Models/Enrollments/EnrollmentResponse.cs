using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record EnrollmentResponse(
        Guid Id,
        Guid SurfClassId,
        Guid StudentId,
        string StudentName,
        string? StudentSurnames,
        string? StudentPhoto,
        EnrollmentStatus Status,
        string? Comment,
        IReadOnlyList<AttachmentResponse> Attachments);
}
