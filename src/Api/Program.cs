using BaseTemplate.Api.Authorization;
using BaseTemplate.Api.Extensions;
using BaseTemplate.Api.Middlewares;
using BaseTemplate.Application;
using BaseTemplate.Infrastructure;
using BaseTemplate.Infrastructure.Persistence;
using BaseTemplate.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, lc) =>
    {
        lc.ReadFrom.Configuration(ctx.Configuration)
          .Enrich.FromLogContext()
          .Enrich.WithMachineName()
          .Enrich.WithEnvironmentName();

        if (ctx.HostingEnvironment.IsProduction())
        {
            lc.WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter())
              .WriteTo.File(
                  new Serilog.Formatting.Json.JsonFormatter(),
                  "logs/app-.log",
                  rollingInterval: RollingInterval.Day);
        }
        else
        {
            lc.WriteTo.Console(outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {SourceContext} {Message:lj}{NewLine}{Exception}")
              .WriteTo.File("logs/app-.log",
                  rollingInterval: RollingInterval.Day,
                  outputTemplate: "{Timestamp:o} [{Level:u3}] [{CorrelationId}] {SourceContext} {Message:lj}{NewLine}{Exception}");
        }
    });

    builder.Services.AddApplication();
    builder.Services.AddApplicationSettings(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddCurrentUser();
    builder.Services.AddControllers();
    builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
    builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
    builder.Services.AddAuthorization();
    builder.Services.AddOpenApiWithJwt();
    builder.Services.AddHealthChecksWithDependencies(builder.Configuration);
    builder.Services.AddObservability(builder.Configuration);
    builder.Services.AddResponseCompression(opts => opts.EnableForHttps = true);
    builder.Services.AddRateLimiter(opts =>
    {
        opts.GlobalLimiter = System.Threading.RateLimiting.PartitionedRateLimiter
            .Create<HttpContext, string>(ctx =>
                System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
                    ctx.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1)
                    }));
        opts.RejectionStatusCode = 429;
    });

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<BaseTemplate.Application.Common.Interfaces.IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Staging"))
        {
            await db.Database.MigrateAsync();
            await SeedData.SeedAsync(db, hasher, logger);
        }
    }

    app.UseResponseCompression();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseSerilogRequestLogging(opts =>
        opts.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms");

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(opts =>
        {
            opts.Title = "BaseTemplate API";
            opts.OpenApiRoutePattern = "/openapi/{documentName}.json";
        });
    }

    app.UseHttpsRedirection();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthCheckEndpoints();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
