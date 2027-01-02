using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Expenses
{
    public sealed record ListExpensesRequest
    {
        public DateOnly? From { get; init; }
        public DateOnly? To { get; init; }
        public ExpenseType? Type { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;
    }
}
