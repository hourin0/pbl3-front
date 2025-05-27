using System.Net.Http.Json;

namespace pbl3_front.Services;
public class ViolationService {
    public ViolationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Violation>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Violation>>("api/violation");

    public async Task<Models.Violation?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<Models.Violation>($"api/violation/{id}");

    public async Task<List<Models.Violation>?> SearchAsync(string searchTerm)
    {
        var violations = await GetAsync();
        if (violations == null) return new List<Models.Violation>();

        searchTerm = searchTerm.ToLower();
        return violations.Where(v => 
            v.MoTa.ToLower().Contains(searchTerm) ||
            v.Id.ToString().Contains(searchTerm) ||
            v.MucPhat.ToString().Contains(searchTerm)
        ).ToList();
    }

    public async Task<Models.Violation> CreateAsync(Models.Violation violation)
    {
        var response = await _http.PostAsJsonAsync("api/violation", violation);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.Violation>();
    }

    public async Task UpdateAsync(Models.Violation violation)
        => await _http.PutAsJsonAsync($"api/violation/{violation.Id}", violation);

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/violation/{id}");

    // Legacy method to maintain backward compatibility
    public async Task<List<Models.Violation>?> GetViolationsAsync()
        => await GetAsync();

    private readonly HttpClient _http;
}

