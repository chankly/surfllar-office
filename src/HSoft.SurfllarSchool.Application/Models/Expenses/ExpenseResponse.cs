using HSoft.SurfllarSchool.Domain.Enumerations;

namespace HSoft.SurfllarSchool.Application.Models.Expenses
{
    public sealed record ExpenseResponse(
        Guid Id,
        string Description,
        DateOnly ExpenseDate,
        decimal Amount,
        ExpenseType Type,
        DateTime CreatedAt);
}
