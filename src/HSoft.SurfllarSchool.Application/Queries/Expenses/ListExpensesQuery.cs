using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Expenses;
using HSoft.SurfllarSchool.Domain.Enumerations;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Expenses
{
    public sealed record ListExpensesQuery(
        DateOnly? From,
        DateOnly? To,
        ExpenseType? Type,
        int Page,
        int PageSize) : IRequest<Result<ExpenseListResponse, AppError>>;
}
