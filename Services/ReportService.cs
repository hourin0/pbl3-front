using System.Net.Http.Json;

namespace pbl3_front.Services;
public class ReportService {
    public ReportService(HttpClient http)
    {
        _http = http;
    }    public async Task<List<Models.Report>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Report>>("api/report?include=Person,Vehicle,Police");    public async Task<Models.Report?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<Models.Report>($"api/report/{id}?include=Person,Vehicle,Police,Vehicle.Type,Vehicle.Brand");    // Methods related to ReportInfo have been moved to ReportInfoService

    // Đảm bảo phương thức không trả về null
    public async Task<List<Models.Report>> SearchAsync(string searchTerm)
    {
        var reports = await GetAsync();
        if (reports == null) return new List<Models.Report>();
        
        searchTerm = searchTerm.ToLower();
        return reports.Where(r => 
            (r.DiaDiem?.ToLower().Contains(searchTerm) ?? false) ||
            r.Id.ToString().Contains(searchTerm) ||
            (r.Person?.HoTen?.ToLower().Contains(searchTerm) ?? false) ||
            (r.Vehicle?.Id?.ToLower().Contains(searchTerm) ?? false) ||
            (r.Police?.Id?.ToLower().Contains(searchTerm) ?? false)
        ).ToList();
    }

    public async Task<Models.Report> CreateAsync(Models.Report report)
    {
        var response = await _http.PostAsJsonAsync("api/report", report);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.Report>();
    }

    public async Task UpdateAsync(Models.Report report)
        => await _http.PutAsJsonAsync($"api/report/{report.Id}", report);

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/report/{id}");    // Methods related to ReportInfo have been moved to ReportInfoService

    private readonly HttpClient _http;
}

