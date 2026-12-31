namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record UpdateEnrollmentCommentRequest
    {
        public string? Comment { get; init; }
    }
}
