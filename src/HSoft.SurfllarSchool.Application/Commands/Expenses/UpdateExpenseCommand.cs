using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Expenses;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    public sealed record UpdateExpenseCommand(Guid ExpenseId, UpdateExpenseRequest Expense) : IRequest<Result<Guid, AppError>>;
}
