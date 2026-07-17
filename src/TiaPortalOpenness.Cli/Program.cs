using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TiaPortalOpenness.Application.Abstractions;
using TiaPortalOpenness.Infrastructure;

try
{
    HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

    builder.Logging.ClearProviders();
    builder.Logging.AddSimpleConsole(options =>
    {
        options.SingleLine = true;
        options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    });

    builder.Services.AddTiaPortalInfrastructure(builder.Configuration);

    using IHost host = builder.Build();
    using IServiceScope scope = host.Services.CreateScope();
    using ITiaPortalSession session = scope.ServiceProvider.GetRequiredService<ITiaPortalSession>();

    session.Start();
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Application failed: {exception.Message}");
    return 1;
}
