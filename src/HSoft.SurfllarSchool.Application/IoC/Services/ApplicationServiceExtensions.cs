using FluentValidation;
using HSoft.SurfllarSchool.Application.Behaviors;
using HSoft.SurfllarSchool.Application.Queries.Customers;
using HSoft.SurfllarSchool.Domain.DomainEvents;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace HSoft.SurfllarSchool.Application.IoC.Services
{
    public static class ApplicationServiceExtensions
    {
        public static void RegisterMediator(this IServiceCollection services)
        {
            services.AddMediator(options =>
            {
                options.Namespace = "Performance.RefereeEvaluator.Application";
                options.ServiceLifetime = ServiceLifetime.Scoped;
                options.GenerateTypesAsInternal = true;
                options.NotificationPublisherType = typeof(ForeachAwaitPublisher);
                // Domain assembly must be included so the source generator can match
                // INotificationHandler<T> implementations to the notification types they handle.
                options.Assemblies = [typeof(ApplicationServiceExtensions).Assembly, typeof(MatchCreatedDomainEvent).Assembly];
                options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
                options.StreamPipelineBehaviors = [];
            });
        }

        public static void AddValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<GetMatchQuery>();
        }
    }
}
