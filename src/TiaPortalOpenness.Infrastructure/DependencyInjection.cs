using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TiaPortalOpenness.Application.Abstractions;
using TiaPortalOpenness.Application.CrossReferences;
using TiaPortalOpenness.Infrastructure.Configuration;
using TiaPortalOpenness.Infrastructure.CrossReferences;
using TiaPortalOpenness.Infrastructure.Sessions;

namespace TiaPortalOpenness.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTiaPortalInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<TiaPortalOptions>()
            .Bind(configuration.GetSection(TiaPortalOptions.SectionName));

        services.AddTransient<ITiaPortalSession, UnconfiguredTiaPortalSession>();
        services.AddSingleton<ICrossReferenceDataSource, DemoCrossReferenceDataSource>();
        services.AddSingleton<ICrossReferenceExporter, ClosedXmlCrossReferenceExporter>();

        return services;
    }
}
