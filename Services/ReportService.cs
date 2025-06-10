using System.Net.Http.Json;

namespace pbl3_front;
public class ReportService {
    public ReportService(HttpClient http)
    {
        _http = http;
    }    public async Task<List<Models.ReportInfo>?> GetReportsAsync()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/reportinfo?_t={timestamp}";
        
        Console.WriteLine($"ReportService: Fetching reports from {url}");
        
        try
        {
            var result = await _http.GetFromJsonAsync<List<Models.ReportInfo>>(url);
            Console.WriteLine($"ReportService: Got {result?.Count ?? 0} reports");
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ReportService: Error fetching reports: {ex.Message}");
            return null;
        }
    }    public async Task<List<Models.ReportVio>?> GetReportViosAsync()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/reportinfo?_t={timestamp}";
        
        var reports = await _http.GetFromJsonAsync<List<Models.ReportInfo>>(url);

        if (reports == null)
            return new();

        return Models.ReportVio.GroupReports(reports);
    }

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
    }    public async Task<List<Models.Violation>?> GetViolationsAsync(
        int reportId)
    {
        try {
            var reportInfos = await _http
                .GetFromJsonAsync<List<Models.ReportInfo>>(
                    $"api/reportinfo/report/{reportId}"
                );
            if (reportInfos == null || !reportInfos.Any())
                return new List<Models.Violation>();

            return reportInfos
                .Where(ri => ri.Violation != null)
                .Select(ri => ri.Violation!)
                .ToList();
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
            Console.WriteLine($"ReportService: Creating report for PersonId={r.PersonId}, VehicleId={r.VehicleId}, Violations={vs.Count}");
            
            var response = await _http.PostAsJsonAsync("api/report", r);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"ReportService: Failed to create report. Status: {response.StatusCode}");
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"ReportService: Error content: {errorContent}");
                return false;
            }

            var createdReport = await response.Content
                .ReadFromJsonAsync<Models.Report>();
            
            Console.WriteLine($"ReportService: Report created successfully with Id={createdReport?.Id}");

            foreach (var v in vs) {
                if (v?.Id == null) continue;
                
                Console.WriteLine($"ReportService: Creating ReportInfo for ReportId={createdReport!.Id}, ViolationId={v.Id}");
                
                var rinf = new Models.ReportInfo {
                    ReportId = createdReport!.Id,
                    ViolationId = v.Id
                };

                var result = await _http.PostAsJsonAsync(
                    "api/reportinfo",
                    rinf
                );

                if (!result.IsSuccessStatusCode)
                {
                    Console.WriteLine($"ReportService: Failed to create ReportInfo. Status: {result.StatusCode}");
                    var errorContent = await result.Content.ReadAsStringAsync();
                    Console.WriteLine($"ReportService: Error content: {errorContent}");
                    return false;
                }
                
                Console.WriteLine($"ReportService: ReportInfo created successfully for ViolationId={v.Id}");
            }

            Console.WriteLine($"ReportService: All {vs.Count} ReportInfos created successfully");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ReportService: Exception in CreateAsync: {ex.Message}");
            return false;
        }
    }

    private readonly HttpClient _http;
}

