using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Dapper;
using Diyametrik.Infrastructure.Agents;
using Diyametrik.Infrastructure.Clients;
using Diyametrik.Infrastructure.Security;
using Diyametrik.Infrastructure.Settings;
using Diyametrik.Infrastructure.Tools;
using Diyametrik.Repository.Abstract;
using Diyametrik.Repository.Concrete;
using Diyametrik.Repository.Utilities;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Concrete;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Mappings;
using Diyametrik.Web.Handlers;
using Diyametrik.Web.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;

namespace Diyametrik.Web.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.Configure<AdminSettings>(configuration.GetSection("AdminSettings"));
            services.Configure<LlmSettings>(configuration.GetSection("LlmSettings"));
            services.Configure<SecuritySettings>(configuration.GetSection("SecuritySettings"));
        }


        public static void ConfigureLogging(this IServiceCollection services, IWebHostEnvironment environment)
        {
            // The levels are filtered by the "Logging" section, so the file takes everything that gets through.
            var logger = new LoggerConfiguration()
                .MinimumLevel.Is(LogEventLevel.Verbose)
                .WriteTo.File(
                    Path.Combine(environment.ContentRootPath, "App_Data", "logs", "log-.txt"),
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {EventId} {TraceId} {Message:lj}{NewLine}{Exception}",
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    retainedFileTimeLimit: TimeSpan.FromDays(14))
                .CreateLogger();

            // AddSerilog would let every level through; a plain provider keeps the "Logging" section in charge.
            services.AddLogging(logging => logging.AddProvider(new SerilogLoggerProvider(logger, dispose: true)));
        }


        public static void ConfigureDatabase(this IServiceCollection services)
        {
            DefaultTypeMap.MatchNamesWithUnderscores = true;
            SqlMapper.AddTypeHandler(new UtcDateTimeHandler());

            services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        }


        public static void ConfigureAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "Diyametrik.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.LoginPath = "/giris";
                    options.LogoutPath = "/cikis";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;

                    options.Events.OnRedirectToLogin = context =>
                    {
                        if (context.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        }

                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                    options.Events.OnValidatePrincipal = async context =>
                    {
                        if (context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() is null)
                        {
                            return;
                        }

                        var service = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>();
                        var userId = Guid.Parse(context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
                        var session = await service.Auth.GetSessionAsync(userId, context.HttpContext.RequestAborted);

                        if (session is null
                            || !context.Principal!.IsInRole(session.Role.ToString())
                            || !string.Equals(context.Principal!.FindFirstValue(ClaimTypes.Version), session.UpdatedAt?.ToString("O"), StringComparison.Ordinal))
                        {
                            context.RejectPrincipal();
                            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        }
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    };
                });

            services.AddAuthorization();
        }


        public static void ConfigureDataProtection(this IServiceCollection services, IWebHostEnvironment environment)
        {
            services.AddDataProtection()
                .SetApplicationName("Diyametrik")
                .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(environment.ContentRootPath, "App_Data", "keys")));
        }


        public static void ConfigureCulture(this IServiceCollection services)
        {
            var culture = new CultureInfo("tr-TR");

            services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture(culture);
                options.SupportedCultures = [culture];
                options.SupportedUICultures = [culture];
            });
        }


        public static void ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add<AutoValidateAntiforgeryTokenAttribute>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        }


        public static void ConfigureValidation(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressMapClientErrors = true;
                options.InvalidModelStateResponseFactory = context => context.ToValidationResponse(ErrorCodes.BadRequest);
            });
        }


        public static void ConfigureExceptionHandling(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();
        }


        public static void ConfigureRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = (context, _) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) && retryAfter > TimeSpan.FromMinutes(1))
                    {
                        throw new TooManyRequestsException("Bağlantınızdan bugün çok fazla istek geldi. Yapay zekayı yarın yeniden kullanabilirsiniz.", ErrorCodes.DailyRequestLimitReached);
                    }

                    return ValueTask.CompletedTask;
                };

                options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));

                options.AddPolicy("ai", context => RateLimitPartition.Get(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => RateLimiter.CreateChained(
                        new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }),
                        new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromDays(1) }))));

                options.AddPolicy("export", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
            });
        }


        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRepositoryManager, RepositoryManager>();
        }


        public static void ConfigureServiceManager(this IServiceCollection services)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
        }


        public static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IMeasurementRepository, MeasurementRepository>();
            services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
            services.AddScoped<IChartCommentRepository, ChartCommentRepository>();
            services.AddScoped<IVisitRepository, VisitRepository>();
        }


        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IMeasurementService, MeasurementService>();
            services.AddScoped<IChatMessageService, ChatMessageService>();
            services.AddScoped<IChartCommentService, ChartCommentService>();
            services.AddScoped<IVisitService, VisitService>();
        }


        public static void RegisterInfrastructures(this IServiceCollection services)
        {
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IVisitorHasher, VisitorHasher>();
            services.AddSingleton<IQueryClient, QueryClient>();
            services.AddSingleton<ChatTools>();
            services.AddSingleton<IAnalysisAgents, AnalysisAgents>();
            services.AddSingleton<ILlmClient, LlmClient>();
        }


        public static void ConfigureMapping(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(options =>
            {
                options.LicenseKey = configuration["AutoMapperSettings:LicenseKey"];
                options.AddMaps(typeof(MappingProfile).Assembly);
            });
        }
    }
}
