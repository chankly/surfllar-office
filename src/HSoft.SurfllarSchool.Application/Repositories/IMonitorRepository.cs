using HSoft.SurfllarSchool.Domain.Primitives;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface IMonitorRepository : IBaseRepository<Monitor>
    {
        Task<Monitor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Monitor> Items, int TotalCount)> ListAsync(
            string? email,
            string? name,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
        Task<bool> HasBlockingClassAsync(Guid monitorId, DateTime nowUtc, CancellationToken cancellationToken = default);
    }
}
