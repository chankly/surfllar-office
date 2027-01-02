using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using HSoft.SurfllarSchool.Domain.Entities.Expenses;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Expenses
{
    internal sealed class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Result<Guid, AppError>>
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICurrentUserService _currentUserService;

        public CreateExpenseCommandHandler(
            IExpenseRepository expenseRepository,
            ICurrentUserService currentUserService)
        {
            _expenseRepository = expenseRepository;
            _currentUserService = currentUserService;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            var createdByMonitorId = _currentUserService.UserId;
            if (createdByMonitorId is null)
                return Result.Failure<Guid, AppError>(AppError.BadRequest("Authenticated monitor could not be determined."));

            var data = request.Expense;
            var expense = Expense.Create(
                Guid.NewGuid(),
                data.Description,
                data.ExpenseDate,
                data.Amount,
                data.Type!.Value,
                DateTime.UtcNow,
                createdByMonitorId.Value);

            await _expenseRepository.Add(expense);

            return Result.Success<Guid, AppError>(expense.Id);
        }
    }
}
