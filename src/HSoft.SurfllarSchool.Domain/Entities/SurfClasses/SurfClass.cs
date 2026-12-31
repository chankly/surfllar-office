using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.SurfClasses
{
    public sealed class SurfClass : Entity, IAggregateRoot
    {
        private readonly List<Enrollment> _enrollments = [];

        public DateTime ScheduledAt { get; private set; }
        public string Spot { get; private set; } = string.Empty;
        public Guid MonitorId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid CreatedByMonitorId { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public Guid? DeletedByMonitorId { get; private set; }

        public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();

        private SurfClass() { }
        private SurfClass(Guid id) : base(id) { }

        public static SurfClass Create(
            Guid id,
            DateTime scheduledAtUtc,
            string spot,
            Guid monitorId,
            DateTime createdAtUtc,
            Guid createdByMonitorId)
        {
            return new SurfClass(id)
            {
                ScheduledAt = EnsureUtc(scheduledAtUtc),
                Spot = spot.Trim(),
                MonitorId = monitorId,
                CreatedAt = EnsureUtc(createdAtUtc),
                CreatedByMonitorId = createdByMonitorId
            };
        }

        public void MarkAsDeleted(Guid deletedByMonitorId, DateTime deletedAtUtc)
        {
            if (DeletedAt is not null)
                throw new InvalidOperationException("Class is already deleted.");

            DeletedAt = EnsureUtc(deletedAtUtc);
            DeletedByMonitorId = deletedByMonitorId;
        }

        private static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
