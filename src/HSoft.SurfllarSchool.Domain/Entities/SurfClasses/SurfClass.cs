using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.SurfClasses
{
    public sealed class SurfClass : Entity, IAggregateRoot
    {
        private readonly List<Enrollment> _enrollments = [];

        public DateTime ScheduledAt { get; private set; }
        public string Spot { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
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
            decimal price,
            Guid monitorId,
            DateTime createdAtUtc,
            Guid createdByMonitorId)
        {
            EnsureValidPrice(price);

            return new SurfClass(id)
            {
                ScheduledAt = EnsureUtc(scheduledAtUtc),
                Spot = spot.Trim(),
                Price = price,
                MonitorId = monitorId,
                CreatedAt = EnsureUtc(createdAtUtc),
                CreatedByMonitorId = createdByMonitorId
            };
        }

        public void UpdatePrice(decimal price)
        {
            EnsureValidPrice(price);
            Price = price;
        }

        private static void EnsureValidPrice(decimal price)
        {
            if (price < 0 || decimal.Round(price, 2) != price)
                throw new ArgumentOutOfRangeException(nameof(price), "Price must be non-negative with at most two decimals.");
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
