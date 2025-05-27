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

    private readonly HttpClient _http;
}

