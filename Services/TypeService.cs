using System.Net.Http.Json;
using pbl3_front.Models;

namespace pbl3_front.Services;
public class TypeService {
    public TypeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Type>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Type>>("api/type");
    
    public async Task<Models.Type?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<Models.Type>($"api/type/{id}");

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/type/{id}");

    public async Task UpdateAsync(Models.Type type)
        => await _http.PutAsJsonAsync($"api/type/{type.Id}", type);
    
    public async Task CreateAsync(Models.Type type)
        => await _http.PostAsJsonAsync("api/type", type);

    private readonly HttpClient _http;
}

