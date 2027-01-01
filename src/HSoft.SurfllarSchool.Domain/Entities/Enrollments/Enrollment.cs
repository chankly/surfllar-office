using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Enrollments
{
    public sealed class Enrollment : Entity, IAggregateRoot
    {
        private readonly List<Attachment> _attachments = [];

        public Guid SurfClassId { get; private set; }
        public Guid StudentId { get; private set; }
        public EnrollmentStatus Status { get; private set; }
        public string? Comment { get; private set; }

        public Student Student { get; private set; } = null!;
        public SurfClass SurfClass { get; private set; } = null!;
        public IReadOnlyCollection<Attachment> Attachments => _attachments.AsReadOnly();

        private Enrollment() { }
        private Enrollment(Guid id) : base(id) { }

        public static Enrollment Create(Guid id, Guid surfClassId, Guid studentId)
        {
            return new Enrollment(id)
            {
                SurfClassId = surfClassId,
                StudentId = studentId,
                Status = EnrollmentStatus.Reserved
            };
        }

        public void ChangeStatus(EnrollmentStatus status)
        {
            Status = status;
        }

        public void UpdateComment(string? comment)
        {
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        }

        public Attachment AddAttachment(
            Guid attachmentId,
            string fileName,
            string storedPath,
            string contentType,
            long sizeBytes,
            DateTime uploadedAtUtc)
        {
            var attachment = Attachment.Create(attachmentId, Id, fileName, storedPath, contentType, sizeBytes, uploadedAtUtc);
            _attachments.Add(attachment);
            return attachment;
        }

        public void RemoveAttachment(Attachment attachment)
        {
            _attachments.Remove(attachment);
        }
    }
}
