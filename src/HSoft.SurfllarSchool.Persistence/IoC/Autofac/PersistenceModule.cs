using Autofac;
using HSoft.SurfllarSchool.Application.Services;
using HSoft.SurfllarSchool.Persistence.Identity;
using HSoft.SurfllarSchool.Persistence.Services;

namespace HSoft.SurfllarSchool.Persistence.IoC.Autofac
{
    public class PersistenceModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            RegisterRepositories(builder);
            RegisterMigrationsService(builder);
            RegisterIdentityServices(builder);
        }

        private void RegisterRepositories(ContainerBuilder builder)
        {
            builder
                .RegisterAssemblyTypes(ThisAssembly)
                .InstancePerLifetimeScope()
                .Where(type => type.Name.EndsWith("Repository") && !type.Name.StartsWith("Caching"))
                .AsImplementedInterfaces();

            //builder.RegisterDecorator<CachingLookupValueRepository, ILookupValueRepository>();
        }

        private static void RegisterMigrationsService(ContainerBuilder builder)
        {
            builder.RegisterType<MigrationService>()
                .InstancePerLifetimeScope()
                .As<IMigrationService>();
        }

        private static void RegisterIdentityServices(ContainerBuilder builder)
        {
            builder.RegisterType<MonitorAccountService>()
                .InstancePerLifetimeScope()
                .As<IMonitorAccountService>();
        }
    }
}
