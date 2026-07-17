using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TiaPortalOpenness.Application.Abstractions;
using TiaPortalOpenness.Infrastructure.Configuration;

namespace TiaPortalOpenness.Infrastructure.Sessions;

internal sealed class UnconfiguredTiaPortalSession : ITiaPortalSession
{
    private readonly TiaPortalOptions _options;
    private readonly ILogger<UnconfiguredTiaPortalSession> _logger;
    private bool _disposed;

    public UnconfiguredTiaPortalSession(
        IOptions<TiaPortalOptions> options,
        ILogger<UnconfiguredTiaPortalSession> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);

        _options = options.Value;
        _logger = logger;
    }

    public bool IsStarted { get; private set; }

    public void Start()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (string.IsNullOrWhiteSpace(_options.Version))
        {
            throw new InvalidOperationException(
                "TIA Portal version is not configured. Select and verify a Siemens-documented version before adding the Siemens.Engineering adapter.");
        }

        _logger.LogWarning(
            "TIA Portal {Version} is configured, but no verified Siemens.Engineering adapter has been registered yet.",
            _options.Version);

        throw new NotSupportedException(
            "No Siemens Openness adapter has been implemented because the API version has not yet been verified against official Siemens documentation.");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        IsStarted = false;
        _disposed = true;
    }
}
