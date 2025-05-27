using System.Net.Http.Json;

namespace pbl3_front.Services;
public class ReportInfoService {
    public ReportInfoService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.ReportInfo>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.ReportInfo>>("api/reportinfo?include=Report,Violation");

    public async Task<Models.ReportInfo?> GetByIdsAsync(int reportId, int violationId)
        => await _http.GetFromJsonAsync<Models.ReportInfo>($"api/reportinfo/{reportId}/{violationId}?include=Report,Violation");

    public async Task<List<Models.ReportInfo>?> GetByReportIdAsync(int reportId)
        => await _http.GetFromJsonAsync<List<Models.ReportInfo>>($"api/reportinfo/report/{reportId}?include=Report,Violation");

    public async Task<List<Models.ReportInfo>?> GetByViolationIdAsync(int violationId)
        => await _http.GetFromJsonAsync<List<Models.ReportInfo>>($"api/reportinfo/violation/{violationId}?include=Report,Violation");

    public async Task<Models.ReportInfo> CreateAsync(Models.ReportInfo reportInfo)
    {
        var response = await _http.PostAsJsonAsync("api/reportinfo", reportInfo);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Models.ReportInfo>();
    }

    public async Task UpdateAsync(Models.ReportInfo reportInfo)
        => await _http.PutAsJsonAsync($"api/reportinfo/{reportInfo.ReportId}/{reportInfo.ViolationId}", reportInfo);

    public async Task DeleteAsync(int reportId, int violationId)
        => await _http.DeleteAsync($"api/reportinfo/{reportId}/{violationId}");

    private readonly HttpClient _http;
}
