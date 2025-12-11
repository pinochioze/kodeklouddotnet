
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Health check support and startup marker
builder.Services.AddSingleton<KodeKloudApp.Services.StartupStatus>();
builder.Services.AddHostedService<KodeKloudApp.HostedServices.StartupMarkerHostedService>();
builder.Services.AddHealthChecks()
    .AddCheck<KodeKloudApp.Health.StartupHealthCheck>("startup");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Use custom access logging middleware
app.UseMiddleware<KodeKloudApp.Middleware.AccessLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

// Liveness: minimal, just indicate the process is alive.
app.MapGet("/health/live", () => Results.Ok(new { status = "Healthy" }));

// Readiness: run all registered health checks (in this app it's the startup check).
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString(), description = e.Value.Description }),
            totalDuration = report.TotalDuration.ToString()
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
    }
});

// Startup probe: specifically target the startup health check so Kubernetes can wait until initialization finishes.
app.MapHealthChecks("/health/startup", new HealthCheckOptions
{
    Predicate = (check) => check.Name == "startup",
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString(), description = e.Value.Description }),
            totalDuration = report.TotalDuration.ToString()
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
    }
});

app.Run();
