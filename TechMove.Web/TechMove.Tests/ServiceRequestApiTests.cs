using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

public class ServiceRequestApiTests
{
    private readonly HttpClient _client = new HttpClient();
    private const string BaseUrl = "http://localhost:5001";

    [Fact]
    public async Task Get_ServiceRequests_Returns_OK()
    {
        var response = await _client.GetAsync($"{BaseUrl}/api/ServiceRequests");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.NotNull(json);
    }

    [Fact]
    public async Task Get_Contracts_Returns_OK()
    {
        var response = await _client.GetAsync($"{BaseUrl}/api/Contracts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.NotNull(json);
    }

    [Fact]
    public async Task Get_Contracts_Returns_JSON()
    {
        var response = await _client.GetAsync($"{BaseUrl}/api/Contracts");

        var contentType = response.Content.Headers.ContentType?.MediaType;
        Assert.Equal("application/json", contentType);
    }
}