using Honamic.SepidarApi.HttpClients;
using Honamic.SepidarApi.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Honamic.SepidarApi.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Sepidar multi-profile client. Resolve <see cref="ISepidarClientFactory"/>
    /// and call <c>Create(options)</c> per profile.
    /// </summary>
    public static IServiceCollection AddSepidarApi(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IBearerTokenStore, InMemoryBearerTokenStore>();
        services.TryAddSingleton<SepidarSharedHandler>();
        services.TryAddSingleton<ISepidarClientFactory, SepidarClientFactory>();

        return services;
    }
}
