using Honamic.SepidarApi.ApiServices.Devices;
using Honamic.SepidarApi.ApiServices.Quotations;
using Honamic.SepidarApi.ApiServices.Stocks;
using Honamic.SepidarApi.HttpClients;
using Honamic.SepidarApi.Options;
using Honamic.SepidarApi.Services.Currencies;
using Honamic.SepidarApi.Services.Customers;
using Honamic.SepidarApi.Services.Items;
using Honamic.SepidarApi.Services.Users;
using Honamic.SepidarApi.Tokens;

namespace Honamic.SepidarApi;

/// <summary>
/// Creates an <see cref="ISepidarClient"/> for a specific profile. Resolve this from DI and
/// call <see cref="Create"/> per profile to talk to multiple Sepidar instances.
/// </summary>
public interface ISepidarClientFactory
{
    ISepidarClient Create(SepidarApiOptions options);
}

/// <summary>All Sepidar API services, each bound to a single connection/profile.</summary>
public interface ISepidarClient
{
    DeviceApiService Devices { get; }
    UserApiService Users { get; }
    ItemApiService Items { get; }
    UnitApiService Units { get; }
    CurrencyApiService Currencies { get; }
    SaleTypeApiService SaleTypes { get; }
    CustomerApiService Customers { get; }
    StockApiService Stocks { get; }
    GeneralApiService Generals { get; }
    QuotationApiService Quotations { get; }
}

internal sealed class SepidarClientFactory : ISepidarClientFactory
{
    private readonly SepidarSharedHandler _sharedHandler;
    private readonly IBearerTokenStore _tokenStore;

    public SepidarClientFactory(SepidarSharedHandler sharedHandler, IBearerTokenStore tokenStore)
    {
        _sharedHandler = sharedHandler;
        _tokenStore = tokenStore;
    }

    public ISepidarClient Create(SepidarApiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var connection = new SepidarConnection(options, _sharedHandler.Handler, _tokenStore);
        return new SepidarClient(connection);
    }
}

internal sealed class SepidarClient : ISepidarClient
{
    public SepidarClient(SepidarConnection connection)
    {
        Devices = new DeviceApiService(connection);
        Users = new UserApiService(connection);
        Items = new ItemApiService(connection);
        Units = new UnitApiService(connection);
        SaleTypes = new SaleTypeApiService(connection);
        Customers = new CustomerApiService(connection);
        Stocks = new StockApiService(connection);
        Generals = new GeneralApiService(connection);
        Quotations = new QuotationApiService(connection);
        Currencies = new CurrencyApiService(connection);
    }

    public DeviceApiService Devices { get; }
    public UserApiService Users { get; }
    public ItemApiService Items { get; }
    public UnitApiService Units { get; }
    public CurrencyApiService Currencies { get; }
    public SaleTypeApiService SaleTypes { get; }
    public CustomerApiService Customers { get; }
    public StockApiService Stocks { get; }
    public GeneralApiService Generals { get; }
    public QuotationApiService Quotations { get; }
}
