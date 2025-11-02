using System.Net;
using System.Text.Json;
using Application.DTOs;
using Shared.Enums;

namespace Application.Services.Services;

public class SeedApiClientService
{
    private readonly HttpClient _client;
    private readonly string _baseUrl = @"https://localhost:5024/seeds";
    
    static string RouteGetAllSeeds => "{0}/all?criterium={1}&index={2}&count={3}";
    static string RouteGetSeedById => "{0}/{1}";

    private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
    
    public SeedApiClientService(string url = "")
    {
        if(!string.IsNullOrWhiteSpace(url))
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
            Uri uri = new Uri ($"{route}", UriKind.RelativeOrAbsolute);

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
    
    public async Task<IEnumerable<SeedDto>?> GetAllSeeds(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10, params string[] includeProperties)
    {
        string route = string.Format(RouteGetAllSeeds, _baseUrl, criterium, index, count);
        IEnumerable<SeedDto>? result = await GetFromRoute<IEnumerable<SeedDto>>(route);
        return result;
    }
    
    public async Task<SeedDto?> GetNounoursById(long id, params string[] includeProperties)
    {
        string route = string.Format(RouteGetSeedById, _baseUrl, id);
        SeedDto? result = await GetFromRoute<SeedDto>(route);
        return result;
    }
}