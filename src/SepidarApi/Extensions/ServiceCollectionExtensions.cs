using Honamic.SepidarApi.ApiServices.Devices;
using Honamic.SepidarApi.ApiServices.Quotations;
using Honamic.SepidarApi.ApiServices.Stocks;
using Honamic.SepidarApi.HttpClients;
using Honamic.SepidarApi.Options;
using Honamic.SepidarApi.Services.Customers;
using Honamic.SepidarApi.Services.Items;
using Honamic.SepidarApi.Services.Users;
using Honamic.SepidarApi.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Honamic.SepidarApi.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSepidarApiServices(this IServiceCollection services)
    {
        AddCoreServices(services);

        // حالتِ تک‌اتصالِ قدیمی (سازگاری عقب‌رو): اتصالِ «پیش‌فرض» از روی IOptions ساخته می‌شود
        // و سرویس‌ها مستقیم قابل resolve می‌مانند.
        services.TryAddScoped(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<SepidarApiOptions>>().CurrentValue;
            var sharedHandler = sp.GetRequiredService<SepidarSharedHandler>();
            var tokens = sp.GetRequiredService<IBearerTokensStore>();
            return new SepidarHttpClientFactory(options, sharedHandler.Handler, tokens);
        });

        services.AddTransient<DeviceApiService>();
        services.AddTransient<UserApiService>();
        services.AddTransient<ItemApiService>();
        services.AddTransient<UnitApiService>();
        services.AddTransient<SaleTypeApiService>();
        services.AddTransient<CustomerApiService>();
        services.AddTransient<GeneralApiService>();
        services.AddTransient<QuotationApiService>();
        services.AddTransient<StockApiService>();

        return services;
    }

    private static void AddCoreServices(IServiceCollection services)
    {
        services.TryAddSingleton<IBearerTokensStore, InMemoryBearerTokensStore>();
        services.TryAddSingleton<SepidarSharedHandler>();

        // نقطه‌ی ورودِ چندپروفایلی: برای هر پروفایل، Create(options) صدا می‌زنی.
        services.TryAddSingleton<ISepidarClientFactory, SepidarClientFactory>();
    }
}
