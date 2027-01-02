using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Expenses
{
    public sealed record CreateExpenseRequest
    {
        public string Description { get; init; } = string.Empty;
        public DateOnly ExpenseDate { get; init; }
        public decimal Amount { get; init; }
        public ExpenseType? Type { get; init; }
    }
}
