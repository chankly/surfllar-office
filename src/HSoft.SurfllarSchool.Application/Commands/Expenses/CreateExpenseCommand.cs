using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Expenses;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    public sealed record CreateExpenseCommand(CreateExpenseRequest Expense) : IRequest<Result<Guid, AppError>>;
}
