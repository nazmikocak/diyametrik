using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Dapper;
using Diyametrik.Infrastructure.Security;
using Diyametrik.Infrastructure.Settings;
using Diyametrik.Repository.Abstract;
using Diyametrik.Repository.Concrete;
using Diyametrik.Repository.Utilities;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Concrete;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Mappings;
using Diyametrik.Web.Handlers;
using Diyametrik.Web.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Diyametrik.Web.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));
            services.Configure<AdminSettings>(configuration.GetSection(AdminSettings.SectionName));

            // Without its own key the hash of a visitor could be calculated again from an address.
            services.AddOptions<VisitorSettings>()
                .Bind(configuration.GetSection(VisitorSettings.SectionName))
                .Validate(
                    settings => Convert.TryFromBase64String(settings.HashKey, new byte[settings.HashKey.Length], out var length) && length >= 32,
                    "VisitorSettings:HashKey must be a Base64 text of at least 32 bytes.")
                .ValidateOnStart();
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

                    // A redirect would give JavaScript the HTML of the sign-in page instead of an error.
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
                        // Files are asked for with the same cookie; only the pages need the check.
                        if (context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() is null)
                        {
                            return;
                        }

                        var service = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>();
                        var userId = Guid.Parse(context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
                        var session = await service.Auth.GetSessionAsync(userId, context.HttpContext.RequestAborted);

                        // A renewed password changes the stamp, so every older session ends.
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
            // Without lasting keys every restart signs all users out.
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

                options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));

                // The file holds every patient, so it costs more than a page of the list.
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
            services.AddScoped<IVisitRepository, VisitRepository>();
        }


        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IMeasurementService, MeasurementService>();
            services.AddScoped<IVisitService, VisitService>();
        }


        public static void RegisterInfrastructures(this IServiceCollection services)
        {
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IVisitorHasher, VisitorHasher>();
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
