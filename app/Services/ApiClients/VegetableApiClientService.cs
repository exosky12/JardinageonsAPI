using System.Net;
using System.Text.Json;
using DTOs;
using Shared.Enums;

namespace Services.ApiClients;

public class VegetableApiClientService
{
    private readonly HttpClient _client;
    private readonly string _baseUrl = @"https://localhost:7228/vegetables";

    static string RouteGetAllVegetables => "{0}/all?criterium={1}&index={2}&count={3}";
    static string RouteGetVegetableById => "{0}/{1}";

    private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public VegetableApiClientService(string url = "")
    {
        if (!string.IsNullOrWhiteSpace(url))
        {
            _baseUrl = url;
        }
        _client = new HttpClient();
    }

    private async Task<T?> GetFromRoute<T>(string route)
    {
        try
        {
            T? item = default;
            Uri uri = new Uri($"{route}", UriKind.RelativeOrAbsolute);

            HttpResponseMessage response = await _client.GetAsync(uri);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                string content = await response.Content.ReadAsStringAsync();
                item = JsonSerializer.Deserialize<T>(content, _serializerOptions);
            }
            return item;
        }
        catch
        {
            throw new WebException($"The route {route} seems to be invalid");
        }
    }

    public async Task<IEnumerable<VegetableDto>?> GetAllVegetables(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10, params string[] includeProperties)
    {
        string route = string.Format(RouteGetAllVegetables, _baseUrl, criterium, index, count);
        IEnumerable<VegetableDto>? result = await GetFromRoute<IEnumerable<VegetableDto>>(route);
        return result;
    }

    public async Task<VegetableDto?> GetVegetableById(long id, params string[] includeProperties)
    {
        string route = string.Format(RouteGetVegetableById, _baseUrl, id);
        VegetableDto? result = await GetFromRoute<VegetableDto>(route);
        return result;
    }

}
