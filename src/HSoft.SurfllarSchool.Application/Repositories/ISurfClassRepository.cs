using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Application.Repositories
{
    public interface ISurfClassRepository : IBaseRepository<SurfClass>
    {
        Task<SurfClass?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<SurfClass?> GetByIdReadOnlyAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> SlotExistsAsync(Guid monitorId, DateTime scheduledAtUtc, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<SurfClass> Items, int TotalCount)> ListAsync(
            DateOnly? from,
            DateOnly? to,
            string? spot,
            Guid? monitorId,
            bool includeDeleted,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
