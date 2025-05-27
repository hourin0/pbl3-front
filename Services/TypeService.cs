using System.Net.Http.Json;

namespace pbl3_front;
public class TypeService {
    public TypeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Type>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Type>>
            ("api/type");

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/type/{id}");

    public async Task UpdateAsync(Models.Type type)
        => await _http.PutAsJsonAsync($"api/type/{type.Id}", type);

    private readonly HttpClient _http;
}

