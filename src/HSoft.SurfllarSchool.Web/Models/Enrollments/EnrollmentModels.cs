namespace HSoft.SurfllarSchool.Web.Models.Enrollments
{
    public sealed record AttachmentDto(
        Guid Id,
        Guid EnrollmentId,
        string FileName,
        string ContentType,
        long SizeBytes,
        DateTime UploadedAt);

    public sealed record EnrollmentDto(
        Guid Id,
        Guid SurfClassId,
        Guid StudentId,
        string StudentName,
        string? StudentSurnames,
        string? StudentPhoto,
        string Status,
        string? Comment,
        List<AttachmentDto> Attachments);

    public sealed record StudentEnrollmentDto(
        Guid EnrollmentId,
        Guid SurfClassId,
        DateTime ScheduledAt,
        string Spot,
        string Status,
        string? Comment,
        List<AttachmentDto> Attachments);

    public sealed record CreateEnrollmentRequest(Guid StudentId);

    public sealed record UpdateEnrollmentStatusRequest(string Status);

    public sealed record UpdateEnrollmentCommentRequest(string? Comment);
}
