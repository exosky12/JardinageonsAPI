using System.Net;
using System.Text.Json;
using DTOs;
using Shared.Enums;

namespace Services.ApiClients;

public class AdviceApiClientService
{
    private readonly HttpClient _client;
    private readonly string _baseUrl = @"https://localhost:7228/advices";
    
    static string RouteGetAllAdvices => "{0}/all?criterium={1}&index={2}&count={3}";
    static string RouteGetAdviceById => "{0}/{1}";

    private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
    
    public AdviceApiClientService(string url = "")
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
    
    public async Task<IEnumerable<AdviceDto>?> GetAllAdvices(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10, params string[] includeProperties)
    {
        string route = string.Format(RouteGetAllAdvices, _baseUrl, criterium, index, count);
        IEnumerable<AdviceDto>? result = await GetFromRoute<IEnumerable<AdviceDto>>(route);
        return result;
    }
    
    public async Task<AdviceDto?> GetAdviceById(long id, params string[] includeProperties)
    {
        string route = string.Format(RouteGetAdviceById, _baseUrl, id);
        AdviceDto? result = await GetFromRoute<AdviceDto>(route);
        return result;
    }
}