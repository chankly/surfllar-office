using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    internal sealed class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, Result<Guid, AppError>>
    {
        private readonly IExpenseRepository _expenseRepository;

        public UpdateExpenseCommandHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken);
            if (expense is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Expense not found."));

            var data = request.Expense;
            expense.Update(data.Description, data.ExpenseDate, data.Amount, data.Type!.Value);
            await _expenseRepository.Update(expense);

            return Result.Success<Guid, AppError>(expense.Id);
        }
    }
}
