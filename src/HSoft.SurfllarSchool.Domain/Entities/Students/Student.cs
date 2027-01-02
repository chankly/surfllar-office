using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Students
{
    public sealed class Student : Entity, IAggregateRoot
    {
        private readonly List<Enrollment> _enrollments = [];

        public string Name { get; private set; } = string.Empty;
        public string? Surnames { get; private set; }
        public string? Photo { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public DateOnly BirthDate { get; private set; }
        public string? Phone { get; private set; }
        public StudentLevel Level { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();

        private Student() { }
        private Student(Guid id) : base(id) { }

        public static Student Create(
            Guid id,
            string name,
            string? surnames,
            string? photo,
            string email,
            DateOnly birthDate,
            string? phone,
            StudentLevel level,
            DateTime createdAtUtc)
        {
            return new Student(id)
            {
                Name = name.Trim(),
                Surnames = NormalizeOptional(surnames),
                Photo = NormalizeOptional(photo),
                Email = NormalizeEmail(email),
                BirthDate = birthDate,
                Phone = NormalizeOptional(phone),
                Level = level,
                CreatedAt = EnsureUtc(createdAtUtc)
            };
        }

        public void Update(
            string name,
            string? surnames,
            string email,
            DateOnly birthDate,
            string? phone,
            StudentLevel level)
        {
            Name = name.Trim();
            Surnames = NormalizeOptional(surnames);
            Email = NormalizeEmail(email);
            BirthDate = birthDate;
            Phone = NormalizeOptional(phone);
            Level = level;
        }

        public void SetPhoto(string? photo)
        {
            Photo = NormalizeOptional(photo);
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
