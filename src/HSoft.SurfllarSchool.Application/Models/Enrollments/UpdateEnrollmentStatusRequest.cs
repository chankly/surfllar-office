using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record UpdateEnrollmentStatusRequest
    {
        public EnrollmentStatus Status { get; init; }
    }
}
