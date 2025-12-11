namespace KodeKloudApp.Services;

public class StartupStatus
{
    private volatile bool _started;
    public bool IsStarted => _started;
    public void MarkStarted() => _started = true;
}
