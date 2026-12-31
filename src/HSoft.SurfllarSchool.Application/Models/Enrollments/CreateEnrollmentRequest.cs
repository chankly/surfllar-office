namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record CreateEnrollmentRequest
    {
        public Guid StudentId { get; init; }
    }
}
