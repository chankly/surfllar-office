using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Application.Services;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Api.Infrastructure.Seed
{
    public sealed class DatabaseInitializer : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(IServiceScopeFactory scopeFactory, ILogger<DatabaseInitializer> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var services = scope.ServiceProvider;

            var migrationService = services.GetRequiredService<IMigrationService>();
            await migrationService.ApplyMigrationsAsync();

            var monitorRepository = services.GetRequiredService<IMonitorRepository>();
            if (await monitorRepository.AnyAsync(cancellationToken))
                return;

            var seed = services.GetRequiredService<IOptions<ApplicationOptions>>().Value.SeedOptions.FirstMonitor;
            if (seed is null
                || string.IsNullOrWhiteSpace(seed.Name)
                || string.IsNullOrWhiteSpace(seed.Email)
                || string.IsNullOrWhiteSpace(seed.Password))
            {
                _logger.LogWarning("No monitors exist and Seed:FirstMonitor is not fully configured; skipping first monitor seed.");
                return;
            }

            var monitor = Monitor.Create(
                Guid.NewGuid(),
                seed.Name,
                seed.Email,
                null,
                seed.Phone,
                DateTime.UtcNow,
                null);

            var accountService = services.GetRequiredService<IMonitorAccountService>();
            var result = await accountService.CreateAsync(monitor, seed.Password, cancellationToken);
            if (result.IsFailure)
                throw new InvalidOperationException($"Failed to seed the first monitor: {result.Error}");

            _logger.LogInformation("Seeded first monitor {Email}", monitor.Email);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
