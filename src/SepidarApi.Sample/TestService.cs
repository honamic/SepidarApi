using Honamic.SepidarApi;
using Honamic.SepidarApi.Options;
using Microsoft.Extensions.Logging;

public class TestService : ITestService
{
    private readonly ILogger<TestService> _logger;
    private readonly ISepidarClientFactory _clientFactory;

    public TestService(ILogger<TestService> logger, ISepidarClientFactory clientFactory)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _clientFactory = clientFactory ?? throw new ArgumentNullException(nameof(clientFactory));
    }

    public async Task RunAsync()
    {
        var options = new SepidarApiOptions
        {
            GenerationVersion = "110",
            RegistrationCode = "1000d6fa",
            Username = "username",
            Password = "password",
            PublicKey = null,
            BaseUrl = "http://127.0.0.1:7373",
            Timeout = 100,
            AutoLogin = true,
        };

        var client = _clientFactory.Create(options);

        _logger.LogWarning("start ...");

        if (!options.AutoLogin)
        {
            var login = await client.Users.Login(options.Username, options.Password);
            _logger.LogWarning("login token length {Length}", login.Token?.Length);
        }


        var currencies = await client.Currencies.GetCurrencies();
        _logger.LogWarning("Currencies count {Count}", currencies.Count());

        var inventories = await client.Items.GetInventories();
        _logger.LogWarning("Inventories count {Count}", inventories.Count());

        var items = await client.Items.GetItems();
        _logger.LogWarning("items count {Count}", items.Count());

        var customers = await client.Customers.GetCustomers();
        _logger.LogWarning("customers count {Count}", customers.Count());

        var stocks = await client.Stocks.GetStocks();
        _logger.LogWarning("stocks count {Count}", stocks.Count());

        var saleTypes = await client.SaleTypes.GetSaleTypes();
        _logger.LogWarning("saleTypes count {Count}", saleTypes.Count());
    }
}
