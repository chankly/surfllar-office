using HSoft.SurfllarSchool.Domain.Entities.Expenses;
using HSoft.SurfllarSchool.Domain.Enumerations;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface IExpenseRepository : IBaseRepository<Expense>
    {
        Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Expense> Items, int TotalCount, decimal TotalAmount)> ListAsync(
            DateOnly? from,
            DateOnly? to,
            ExpenseType? type,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
