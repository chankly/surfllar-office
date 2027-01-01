using HSoft.SurfllarSchool.Api.Filters;
using HSoft.SurfllarSchool.Api.Infrastructure.Json;
using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Persistence;
using HSoft.SurfllarSchool.Persistence.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text.Json.Serialization;

namespace HSoft.SurfllarSchool.Api.Core
{
    public static class ServicesCollectionExtensions
    {
        public static IServiceCollection AddConfiguredControllers(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddControllers(opt =>
            {
                opt.Filters.Add(typeof(PerformanceAuditFilter));
                opt.Filters.Add(typeof(FluentValidationFilter));
            })
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    opt.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
                });
            services.AddEndpointsApiExplorer();
            services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
            return services;
        }

        public static IServiceCollection AddIdentityAuthentication(this IServiceCollection services, ConfigurationManager configuration)
        {
            services
                .AddIdentityApiEndpoints<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.SignIn.RequireConfirmedEmail = false;
                })
                .AddEntityFrameworkStores<MyCompanyDbContext>();

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            return services;
        }

        public static IServiceCollection AddConfiguredOptions(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddOptions();
            services.Configure<ApplicationOptions>(configuration);
            services.Configure<ApplicationOptions>(options =>
            {
                configuration.GetSection(StorageOptions.SectionName).Bind(options.StorageOptions);
                configuration.GetSection(SeedOptions.SectionName).Bind(options.SeedOptions);
                configuration.GetSection(CorsOptions.SectionName).Bind(options.CorsOptions);
            });
            return services;
        }

        public static IServiceCollection AddConfiguredCors(this IServiceCollection services, ConfigurationManager configuration)
        {
            var allowedOrigins = configuration
                .GetSection(CorsOptions.SectionName)
                .Get<CorsOptions>()?.AllowedOrigins ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                {
                    if (allowedOrigins.Length > 0)
                    {
                        policy.WithOrigins(allowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .WithExposedHeaders("Content-Disposition");
                    }
                });
            });

            return services;
        }

        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                var version = $"v{Domain.Constants.Application.Version}";

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "opaque",
                    In = ParameterLocation.Header,
                    Description = "Paste the accessToken returned by POST /identity/login. Swagger adds the 'Bearer ' prefix automatically."
                });

                c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
                c.SwaggerDoc(version, new OpenApiInfo { Title = Domain.Constants.Application.ApiName, Version = version });
                c.CustomSchemaIds(x => x.FullName);
                c.DescribeAllParametersInCamelCase();
                IncludeAssemblyComments(c);
            });
            return services;
        }

        public static IServiceCollection AddAuthorizationHandlers(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            return services;
        }

        private static void IncludeAssemblyComments(SwaggerGenOptions options)
        {
            try
            {
                var basePath = AppContext.BaseDirectory;
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlContent = Path.Combine(basePath, xmlFile);

                if (!string.IsNullOrWhiteSpace(xmlContent))
                {
                    options.IncludeXmlComments(xmlContent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while loading the xml Documentation:{ex.Message}{ex.StackTrace}");
            }
        }
    }
}
