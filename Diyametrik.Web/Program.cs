using Diyametrik.Web.Extensions;
using Diyametrik.Web.Handlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureLogging(builder.Environment);
builder.Services.ConfigureSettings(builder.Configuration);
builder.Services.ConfigureDatabase();
builder.Services.ConfigureAuthentication();
builder.Services.ConfigureDataProtection(builder.Environment);
builder.Services.ConfigureCulture();
builder.Services.ConfigureControllers();
builder.Services.ConfigureValidation();
builder.Services.ConfigureExceptionHandling();
builder.Services.ConfigureRateLimiting();
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.ConfigureMapping(builder.Configuration);
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();
builder.Services.RegisterInfrastructures();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Runs outside the exception handler, so it also opens the error page for exceptions.
app.UseStatusCodePagesWithReExecute("/hata/{0}");
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<VisitorMiddleware>();

app.MapStaticAssets();
app.MapControllers();

app.Run();
