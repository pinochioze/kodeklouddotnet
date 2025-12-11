using Microsoft.Extensions.Hosting;
using KodeKloudApp.Services;
using System.Threading;
using System.Threading.Tasks;

namespace KodeKloudApp.HostedServices;

public class StartupMarkerHostedService : IHostedService
{
    private readonly IHostApplicationLifetime _lifetime;
    private readonly StartupStatus _status;

    public StartupMarkerHostedService(IHostApplicationLifetime lifetime, StartupStatus status)
    {
        _lifetime = lifetime;
        _status = status;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // When the host reports ApplicationStarted, mark the startup as complete.
        _lifetime.ApplicationStarted.Register(() => _status.MarkStarted());
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
