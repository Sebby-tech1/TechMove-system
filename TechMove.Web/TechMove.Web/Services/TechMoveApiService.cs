using System.Net.Http.Json;
using TechMove.Web.Models;


public class TechMoveApiService
{


    private readonly HttpClient _client;



    public TechMoveApiService(
    HttpClient client)
    {

        _client = client;

    }



    public async Task<List<ServiceRequest>>
    GetRequests()
    {


        return await _client
        .GetFromJsonAsync<List<ServiceRequest>>
        (
        "http://localhost:5001/api/ServiceRequests"
        );


    }


}