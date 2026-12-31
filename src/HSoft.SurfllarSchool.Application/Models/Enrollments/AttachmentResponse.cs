namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record AttachmentResponse(
        Guid Id,
        Guid EnrollmentId,
        string FileName,
        string ContentType,
        long SizeBytes,
        DateTime UploadedAt);
}
