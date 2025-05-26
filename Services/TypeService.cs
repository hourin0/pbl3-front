using System.Net.Http.Json;

namespace pbl3_front;
public class TypeService {
    public TypeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Type>?> GetTypesAsync()
        => await _http.GetFromJsonAsync<List<Models.Type>>
            ("api/type");

    private readonly HttpClient _http;
}

