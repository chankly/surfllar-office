using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    internal sealed class DeleteExpenseCommandHandler : IRequestHandler<DeleteExpenseCommand, Result<Guid, AppError>>
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICurrentUserService _currentUserService;

        public DeleteExpenseCommandHandler(
            IExpenseRepository expenseRepository,
            ICurrentUserService currentUserService)
        {
            _expenseRepository = expenseRepository;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken);
            if (expense is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Expense not found."));

            var deletedByMonitorId = _currentUserService.UserId;
            if (deletedByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            expense.MarkAsDeleted(deletedByMonitorId.Value, DateTime.UtcNow);
            await _expenseRepository.Update(expense);

            return Result.Success<Guid, AppError>(expense.Id);
        }
    }
}
