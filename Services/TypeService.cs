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

    public async Task DeleteTypeAsync(int id)
        => await _http.DeleteAsync($"api/type/{id}");

    public async Task UpdateTypeAsync(Models.Type type)
        => await _http.PutAsJsonAsync($"api/type/{type.Id}", type);

    private readonly HttpClient _http;
}

