using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Expenses;
using HSoft.SurfllarSchool.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class ExpenseRepository(MyCompanyDbContext dbContext) : BaseRepository<Expense>(dbContext), IExpenseRepository
    {
        public Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _dbContext.Expenses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<(IReadOnlyList<Expense> Items, int TotalCount, decimal TotalAmount)> ListAsync(
            DateOnly? from,
            DateOnly? to,
            ExpenseType? type,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Expenses.AsNoTracking().AsQueryable();

            if (from.HasValue)
                query = query.Where(x => x.ExpenseDate >= from.Value);

            if (to.HasValue)
                query = query.Where(x => x.ExpenseDate <= to.Value);

            if (type.HasValue)
                query = query.Where(x => x.Type == type.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var totalAmount = await query.SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m;
            var items = await query
                .OrderByDescending(x => x.ExpenseDate)
                .ThenByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount, totalAmount);
        }
    }
}
