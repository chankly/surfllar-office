using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.Entities.Expenses
{
    public sealed class Expense : Entity, IAggregateRoot
    {
        public string Description { get; private set; } = string.Empty;
        public DateOnly ExpenseDate { get; private set; }
        public decimal Amount { get; private set; }
        public ExpenseType Type { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid CreatedByMonitorId { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public Guid? DeletedByMonitorId { get; private set; }

        private Expense() { }
        private Expense(Guid id) : base(id) { }

        public static Expense Create(
            Guid id,
            string description,
            DateOnly expenseDate,
            decimal amount,
            ExpenseType type,
            DateTime createdAtUtc,
            Guid createdByMonitorId)
        {
            EnsureValid(description, amount, type);

            return new Expense(id)
            {
                Description = description.Trim(),
                ExpenseDate = expenseDate,
                Amount = amount,
                Type = type,
                CreatedAt = EnsureUtc(createdAtUtc),
                CreatedByMonitorId = createdByMonitorId
            };
        }

        public void Update(string description, DateOnly expenseDate, decimal amount, ExpenseType type)
        {
            EnsureValid(description, amount, type);

            Description = description.Trim();
            ExpenseDate = expenseDate;
            Amount = amount;
            Type = type;
        }

        public void MarkAsDeleted(Guid deletedByMonitorId, DateTime deletedAtUtc)
        {
            if (DeletedAt is not null)
                throw new InvalidOperationException("Expense is already deleted.");

            DeletedAt = EnsureUtc(deletedAtUtc);
            DeletedByMonitorId = deletedByMonitorId;
        }

        private static void EnsureValid(string description, decimal amount, ExpenseType type)
        {
            if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 500)
                throw new ArgumentException("Description is required and must not exceed 500 characters.", nameof(description));

            if (amount <= 0 || decimal.Round(amount, 2) != amount)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero with at most two decimals.");

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type), "Expense type is not valid.");
        }

        private static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
