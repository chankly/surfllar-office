using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Services;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SurfllarSchool.Persistence.Identity
{
    public sealed class MonitorAccountService : IMonitorAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly MyCompanyDbContext _dbContext;

        public MonitorAccountService(UserManager<ApplicationUser> userManager, MyCompanyDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task<Result> CreateAsync(Monitor monitor, string password, CancellationToken cancellationToken = default)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    var user = new ApplicationUser
                    {
                        Id = monitor.Id,
                        UserName = monitor.Email,
                        Email = monitor.Email,
                        PhoneNumber = monitor.Phone,
                        EmailConfirmed = true
                    };

                    var identityResult = await _userManager.CreateAsync(user, password);
                    if (!identityResult.Succeeded)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return Result.Failure(string.Join(" ", identityResult.Errors.Select(e => e.Description)));
                    }

                    _dbContext.Monitors.Add(monitor);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return Result.Success();
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }
            });
        }

        public async Task DisableAsync(Guid monitorId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(monitorId.ToString());
            if (user is null)
                return;

            user.LockoutEnabled = true;
            user.LockoutEnd = DateTimeOffset.MaxValue;

            await _userManager.UpdateAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);
        }
    }
}
