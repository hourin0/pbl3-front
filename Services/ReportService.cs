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

    public async Task<Models.Report?> GetReportAsync(int id)
    {
        try {
            return await _http
                .GetFromJsonAsync<Models.Report>(
                    $"api/report/{id}"
                );
        }
        catch {
            return null;
        }
    }

    public async Task<List<Models.Violation>?> GetViolationsAsync(
        int reportId)
    {
        try {
            var reportInfos = await _http
                .GetFromJsonAsync<List<Models.ReportInfo>>(
                    $"api/reportinfo/report/{reportId}"
                );
            if (reportInfos == null || !reportInfos.Any())
                return new List<Models.Violation>();

            return reportInfos.Select(ri => ri.Violation).ToList();
        }
        catch {
            return new List<Models.Violation>();
        }
    }

    public async Task<bool> UpdateAsync(Models.Report report)
    {
        try {
            var response = await _http
                .PutAsJsonAsync(
                    $"api/report/{report.Id}",
                    report
                );
            return response.IsSuccessStatusCode;
        }
        catch {
            return false;
        }
    }    public async Task<bool> CreateAsync(
        Models.Report r,
        List<Models.Violation> vs)
    {
        try
        {
            // Log data being sent for debugging
            Console.WriteLine($"Sending report: PersonId={r.PersonId}, PoliceId={r.PoliceId}, VehicleId={r.VehicleId}, DiaDiem='{r.DiaDiem}', NgayLap={r.NgayLap}");
            
            var response = await _http.PostAsJsonAsync("api/report", r);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error creating report: {response.StatusCode} - {errorContent}");
                return false;
            }

            var createdReport = await response.Content
                .ReadFromJsonAsync<Models.Report>();

            foreach (var v in vs) {
                var rinf = new Models.ReportInfo {
                    ReportId = createdReport.Id,
                    ViolationId = v.Id
                };

                var result = await _http.PostAsJsonAsync(
                    "api/reportinfo",
                    rinf
                );

                if (!result.IsSuccessStatusCode)
                    return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in CreateAsync: {ex.Message}");
            return false;
        }
    }

    private readonly HttpClient _http;
}

