namespace TiaPortalOpenness.Infrastructure.Configuration;

public sealed class TiaPortalOptions
{
    public const string SectionName = "TiaPortal";

    public string? Version { get; init; }

    public bool AttachToExistingProcess { get; init; }
}
