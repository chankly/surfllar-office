using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Expenses;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Expenses
{
    internal sealed class ListExpensesQueryHandler : IRequestHandler<ListExpensesQuery, Result<ExpenseListResponse, AppError>>
    {
        private readonly IExpenseRepository _expenseRepository;

        public ListExpensesQueryHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async ValueTask<Result<ExpenseListResponse, AppError>> Handle(
            ListExpensesQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount, totalAmount) = await _expenseRepository.ListAsync(
                request.From,
                request.To,
                request.Type,
                request.Page,
                request.PageSize,
                cancellationToken);

            var response = items
                .Select(e => new ExpenseResponse(
                    e.Id,
                    e.Description,
                    e.ExpenseDate,
                    e.Amount,
                    e.Type,
                    e.CreatedAt))
                .ToList();

            return Result.Success<ExpenseListResponse, AppError>(
                new ExpenseListResponse(response, request.Page, request.PageSize, totalCount, totalAmount));
        }
    }
}
