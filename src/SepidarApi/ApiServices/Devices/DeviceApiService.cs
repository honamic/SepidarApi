using Honamic.SepidarApi.ApiServices.Devices.Dtos;
using Honamic.SepidarApi.Helper;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.ApiServices.Devices;

public class DeviceApiService : ApiServiceBase
{
    const string DeviceRegisterPath = "/api/Devices/Register/";

    private readonly SepidarConnection _connection;

    public DeviceApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<RegisterResult> Register(string registrationCode, string integrationId)
    {
        var encryptionKey = registrationCode + registrationCode;
        var encryptedData = CryptoHelper.AesEncrypt(encryptionKey, integrationId);

        var data = new RegisterDeviceRequest
        {
            Cypher = encryptedData.Cipher,
            IV = encryptedData.IV,
            IntegrationID = integrationId,
        };

        using var client = _connection.CreateClient();

        var registerResponse = await PostAsync<RegisterDeviceRequest, RegisterDeviceResponse>(client, DeviceRegisterPath, data);
        var publicKey = CryptoHelper.AesDecrypt(encryptionKey, registerResponse.Cypher, registerResponse.IV);
        var deviceName = registerResponse.DeviceTitle;

        return new RegisterResult(publicKey, deviceName);
    }

    public class RegisterResult
    {
        public RegisterResult(string publicKey, string deviceName)
        {
            PublicKey = publicKey;
            DeviceName = deviceName;
        }

        public string PublicKey { get; set; }
        public string DeviceName { get; set; }
    }
}
