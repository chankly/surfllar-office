using Autofac;
using HSoft.SurfllarSchool.Api.Core;
using HSoft.SurfllarSchool.Api.Extensions;
using HSoft.SurfllarSchool.Api.Infrastructure.Security;
using HSoft.SurfllarSchool.Api.Infrastructure.Seed;
using HSoft.SurfllarSchool.Api.Infrastructure.Storage;
using HSoft.SurfllarSchool.Application.IoC.Services;
using HSoft.SurfllarSchool.Application.Services;
using HSoft.SurfllarSchool.Persistence.IoC.Autofac;
using HSoft.SurfllarSchool.Persistence.IoC.Services;

var builder = WebApplication
    .CreateBuilder(args)
    .ConfigureWebApplicationBuilder(ConfigureAutofacContainer, ConfigureServices);

var app = builder.Build();

await app.Configure();
app.LogRuntimeInformation();
await app.RunAsync();

static void ConfigureAutofacContainer(ContainerBuilder builder)
{
    builder.RegisterModule<PersistenceModule>();
}

static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    services.AddMemoryCache().AddDistributedMemoryCache();
    services.RegisterMediator();
    services.AddValidators();
    services.AddDbContextPool(configuration);
    services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();
    services.AddSingleton<IFileStorage, LocalFileStorage>();
    services.AddHostedService<DatabaseInitializer>();
}
