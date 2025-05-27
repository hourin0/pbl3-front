using System.Net.Http.Json;

namespace pbl3_front;
public class BrandService {
    public BrandService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Brand>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Brand>>
            ("api/brand");

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/brand/{id}");

    public async Task UpdateAsync(Models.Brand brand)
        => await _http.PutAsJsonAsync($"api/brand/{brand.Id}", brand);

    private readonly HttpClient _http;
}

