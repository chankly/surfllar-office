using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Monitors
{
    public sealed class Monitor : Entity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string? Photo { get; private set; }
        public string? Phone { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid? CreatedByMonitorId { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public Guid? DeletedByMonitorId { get; private set; }

        private Monitor() { }
        private Monitor(Guid id) : base(id) { }

        public static Monitor Create(
            Guid id,
            string name,
            string email,
            string? photo,
            string? phone,
            DateTime createdAtUtc,
            Guid? createdByMonitorId)
        {
            return new Monitor(id)
            {
                Name = name.Trim(),
                Email = NormalizeEmail(email),
                Photo = NormalizeOptional(photo),
                Phone = NormalizeOptional(phone),
                CreatedAt = EnsureUtc(createdAtUtc),
                CreatedByMonitorId = createdByMonitorId
            };
        }

        public void SetPhoto(string? photo)
        {
            Photo = NormalizeOptional(photo);
        }

        public void MarkAsDeleted(Guid deletedByMonitorId, DateTime deletedAtUtc)
        {
            if (DeletedAt is not null)
                throw new InvalidOperationException("Monitor is already deleted.");

            DeletedAt = EnsureUtc(deletedAtUtc);
            DeletedByMonitorId = deletedByMonitorId;
        }

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
