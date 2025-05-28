using System.Net.Http.Json;

namespace pbl3_front;
public class ViolationService {
    public ViolationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Violation>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Violation>>
            ("api/violation");
            
    public async Task<List<Models.Violation>?> SearchAsync(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return await GetAsync();
            
        try
        {
            return await _http.GetFromJsonAsync<List<Models.Violation>>
                ($"api/violation/search/{term}");
        }
        catch
        {
            // In case of error, return empty list
            return new List<Models.Violation>();
        }
    }

    private readonly HttpClient _http;
}

