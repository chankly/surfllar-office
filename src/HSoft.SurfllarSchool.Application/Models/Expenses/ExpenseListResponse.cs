namespace HSoft.SurfllarSchool.Application.Models.Expenses
{
    public sealed record ExpenseListResponse(
        IReadOnlyList<ExpenseResponse> Items,
        int Page,
        int PageSize,
        int TotalCount,
        decimal TotalAmount);
}
