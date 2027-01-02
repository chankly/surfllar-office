using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    public sealed record DeleteExpenseCommand(Guid ExpenseId) : IRequest<Result<Guid, AppError>>;
}
