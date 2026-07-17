using TiaPortalOpenness.Application.Abstractions;

namespace TiaPortalOpenness.UnitTests;

public sealed class ArchitectureSmokeTests
{
    [Fact]
    public void Session_contract_must_be_disposable()
    {
        Assert.True(typeof(IDisposable).IsAssignableFrom(typeof(ITiaPortalSession)));
    }
}
