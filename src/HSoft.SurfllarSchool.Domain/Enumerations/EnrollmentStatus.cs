namespace HSoft.SurfllarSchool.Domain.Enumerations
{
    public enum EnrollmentStatus
    {
        Reserved = 0,
        CompletedAndPaid = 1,
        CompletedPendingPayment = 2,
        PaidPendingCompletion = 3,
        Cancelled = 4
    }
}
