using CSharpFunctionalExtensions;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;

namespace HSoft.SurfllarSchool.Application.Services
{
    public interface IMonitorAccountService
    {
        Task<Result> CreateAsync(Monitor monitor, string password, CancellationToken cancellationToken = default);
        Task DisableAsync(Guid monitorId, CancellationToken cancellationToken = default);
    }
}
