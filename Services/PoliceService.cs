using System.Net.Http.Json;

namespace pbl3_front.Services;
public class PoliceService {
    public PoliceService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Police>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Police>>("api/police?include=Person");

    public async Task<Models.Police?> GetByIdAsync(string id)
        => await _http.GetFromJsonAsync<Models.Police>($"api/police/{id}?include=Person");public async Task<List<Models.Police>?> SearchAsync(string searchTerm)
    {
        var policeList = await GetAsync();
        if (policeList == null) return new List<Models.Police>();

        searchTerm = searchTerm.ToLower();
        return policeList.Where(p => 
            p.Id.ToLower().Contains(searchTerm) ||
            p.CapBac.ToLower().Contains(searchTerm) ||
            p.DonVi.ToLower().Contains(searchTerm) ||
            p.SoThe.Contains(searchTerm)
        ).ToList();
    }

    public async Task<Models.Police> CreateAsync(Models.Police police)
    {
        var response = await _http.PostAsJsonAsync("api/police", police);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.Police>();
    }

    public async Task UpdateAsync(Models.Police police)
        => await _http.PutAsJsonAsync($"api/police/{police.Id}", police);

    public async Task DeleteAsync(string id)
        => await _http.DeleteAsync($"api/police/{id}");

    private readonly HttpClient _http;
}
