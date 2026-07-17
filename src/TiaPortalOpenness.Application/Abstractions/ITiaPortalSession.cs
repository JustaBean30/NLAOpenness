namespace TiaPortalOpenness.Application.Abstractions;

public interface ITiaPortalSession : IDisposable
{
    bool IsStarted { get; }

    void Start();
}
