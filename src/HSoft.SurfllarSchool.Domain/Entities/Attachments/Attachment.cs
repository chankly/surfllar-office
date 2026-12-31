using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Attachments
{
    public sealed class Attachment : Entity
    {
        public Guid EnrollmentId { get; private set; }
        public string FileName { get; private set; } = string.Empty;
        public string StoredPath { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public long SizeBytes { get; private set; }
        public DateTime UploadedAt { get; private set; }

        private Attachment() { }
        private Attachment(Guid id) : base(id) { }

        public static Attachment Create(
            Guid id,
            Guid enrollmentId,
            string fileName,
            string storedPath,
            string contentType,
            long sizeBytes,
            DateTime uploadedAtUtc)
        {
            return new Attachment(id)
            {
                EnrollmentId = enrollmentId,
                FileName = fileName.Trim(),
                StoredPath = storedPath,
                ContentType = contentType,
                SizeBytes = sizeBytes,
                UploadedAt = uploadedAtUtc.Kind switch
                {
                    DateTimeKind.Utc => uploadedAtUtc,
                    DateTimeKind.Local => uploadedAtUtc.ToUniversalTime(),
                    _ => DateTime.SpecifyKind(uploadedAtUtc, DateTimeKind.Utc)
                }
            };
        }
    }
}
