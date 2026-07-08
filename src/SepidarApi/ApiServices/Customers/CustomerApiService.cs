using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.HttpClients;
using Honamic.SepidarApi.Services.Customers.Dtos;

namespace Honamic.SepidarApi.Services.Customers;

public class CustomerApiService : ApiServiceBase
{
    const string CustomersPath = "/api/customers";

    private readonly SepidarConnection _connection;

    public CustomerApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<ICollection<CustomerResult>> GetCustomers()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<ICollection<CustomerResult>>(client, CustomersPath);
    }

    public async Task<CustomerResult> GetCustomer(int id)
    {
        using var client = _connection.CreateClient();

        return await GetAsync<CustomerResult>(client, $"{CustomersPath}/{id}");
    }
}
