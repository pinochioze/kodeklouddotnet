using Microsoft.Extensions.Diagnostics.HealthChecks;
using KodeKloudApp.Services;
using System.Threading;
using System.Threading.Tasks;

namespace KodeKloudApp.Health;

public class StartupHealthCheck : IHealthCheck
{
    private readonly StartupStatus _status;

    public StartupHealthCheck(StartupStatus status)
    {
        _status = status;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_status.IsStarted)
            return Task.FromResult(HealthCheckResult.Healthy("Application started"));

        return Task.FromResult(HealthCheckResult.Unhealthy("Application still starting"));
    }
}
