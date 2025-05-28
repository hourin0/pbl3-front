using System.Net.Http.Json;

namespace pbl3_front;
public class ReportService {
    public ReportService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.ReportInfo>?> GetReportsAsync()
        => await _http.GetFromJsonAsync<List<Models.ReportInfo>>
            ("api/reportinfo");

    public async Task<bool> CreateAsync(
        Models.Report r,
        List<Models.Violation> vs)
    {
        var response = await _http.PostAsJsonAsync("api/report", r);
        if (!response.IsSuccessStatusCode)
            return false;

        var createdReport = await response.Content
            .ReadFromJsonAsync<Models.Report>();

        foreach (var v in vs) {
            var rinf = new Models.ReportInfo {
                ReportId = createdReport.Id,
                ViolationId = v.Id
            };

            var result = await _http.PostAsJsonAsync("api/reportinfo", rinf);
            if (!result.IsSuccessStatusCode)
                return false;
        }

        return true;
    }

    private readonly HttpClient _http;
}

