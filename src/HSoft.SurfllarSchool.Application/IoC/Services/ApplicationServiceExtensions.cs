using FluentValidation;
using HSoft.SurfllarSchool.Application.Behaviors;
using Monitor = HSoft.SurfllarSchool.Domain.Entities.Monitors.Monitor;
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
                options.Namespace = "HSoft.SurfllarSchool.Application";
                options.ServiceLifetime = ServiceLifetime.Scoped;
                options.GenerateTypesAsInternal = true;
                options.NotificationPublisherType = typeof(ForeachAwaitPublisher);
                // Domain assembly must be included so the source generator can match
                // INotificationHandler<T> implementations to the notification types they handle.
                options.Assemblies = [typeof(ApplicationServiceExtensions).Assembly, typeof(Monitor).Assembly];
                options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
                options.StreamPipelineBehaviors = [];
            });
        }

        public static void AddValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(ApplicationServiceExtensions).Assembly);
        }
    }
}
