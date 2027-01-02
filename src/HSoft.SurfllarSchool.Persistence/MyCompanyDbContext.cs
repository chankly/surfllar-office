using HSoft.SurfllarSchool.Domain.Entities.Attachments;
using HSoft.SurfllarSchool.Domain.Entities.Enrollments;
using HSoft.SurfllarSchool.Domain.Entities.Expenses;
using HSoft.SurfllarSchool.Domain.Entities.Students;
using HSoft.SurfllarSchool.Domain.Entities.SurfClasses;
using HSoft.SurfllarSchool.Persistence.Extensions;
using HSoft.SurfllarSchool.Persistence.Identity;
using Mediator;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;

namespace HSoft.SurfllarSchool.Persistence
{
    public class MyCompanyDbContext : IdentityUserContext<ApplicationUser, Guid>
    {
        private readonly IMediator _mediator;

        public DbSet<Monitor> Monitors => Set<Monitor>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<SurfClass> SurfClasses => Set<SurfClass>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Attachment> Attachments => Set<Attachment>();
        public DbSet<Expense> Expenses => Set<Expense>();

        public MyCompanyDbContext(DbContextOptions<MyCompanyDbContext> options, IMediator mediator) : base(options)
        {
            _mediator = mediator;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyCompanyDbContext).Assembly);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = 0;

            IReadOnlyList<INotification> postCommitEvents = [];

            var strategy = Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                postCommitEvents = await _mediator.DispatchDomainEventsAsync(this, cancellationToken);
                result = await base.SaveChangesAsync(cancellationToken);
            });

            // Outside the execution strategy (not retryable) and after the commit:
            // post-commit handlers can safely read already-persisted data.
            foreach (var domainEvent in postCommitEvents)
                await _mediator.Publish(domainEvent, cancellationToken);

            return result;
        }
    }
}
