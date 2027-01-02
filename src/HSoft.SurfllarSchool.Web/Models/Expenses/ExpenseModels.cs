namespace HSoft.SurfllarSchool.Web.Models.Expenses
{
    public sealed record ExpenseDto(
        Guid Id,
        string Description,
        DateOnly ExpenseDate,
        decimal Amount,
        string Type,
        DateTime CreatedAt);

    public sealed record ExpenseListResponse(
        List<ExpenseDto> Items,
        int Page,
        int PageSize,
        int TotalCount,
        decimal TotalAmount);

    public sealed record CreateExpenseRequest(string Description, DateOnly ExpenseDate, decimal Amount, string Type);

    public sealed record UpdateExpenseRequest(string Description, DateOnly ExpenseDate, decimal Amount, string Type);
}
