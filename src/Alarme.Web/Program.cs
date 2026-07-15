using System.Globalization;
using Alarme.Infrastructure.Extensions;
using Alarme.Web.Auth;
using Alarme.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, config) =>
        config
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection("Auth"));

    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Login";
            options.AccessDeniedPath = "/Login";
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.SlidingExpiration = true;
        });

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });

    builder.Services.AddRazorPages();
    builder.Services.AddHostedService<LembreteSchedulerWorker>();

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    app.UseStaticFiles();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapRazorPages();

    app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();

    if (app.Environment.IsDevelopment())
    {
        // Utilitário só-dev para gerar o valor de Auth__PasswordHash a partir de uma senha em texto puro.
        app.MapGet("/dev/hash", (string senha) => Results.Text(PasswordHasher.Hash(senha))).AllowAnonymous();
    }

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
