using System.Net.Http.Json;
using pbl3_front.Models;
using ReportModel = pbl3_front.Models.Report;

namespace pbl3_front.Services;

public class StatisticsService {
    private readonly HttpClient _http;

    public StatisticsService(HttpClient http)
    {
        _http = http;
    }

    public async Task<FilteredStatistics?> GetStatisticsByFiltersAsync(
        ReportFilterQuery query)
    {
        try {
            // Add timestamp to force refresh
            query.Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();

            var response = await _http.PostAsJsonAsync(
                "api/statistics/statistics-by-filters",
                query);
            if (response.IsSuccessStatusCode)
                return await response.Content
                    .ReadFromJsonAsync<FilteredStatistics>();
            return null;
        }
        catch {
            return null;
        }
    }

    public async Task<List<ReportModel>?> GetReportsByFiltersAsync(
        ReportFilterQuery query)
    {
        try {
            // Add timestamp to force refresh
            query.Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();

            var response = await _http.PostAsJsonAsync(
                "api/statistics/reports-by-filters",
                query);
            if (response.IsSuccessStatusCode)
                return await response.Content
                    .ReadFromJsonAsync<List<ReportModel>>();
            return null;
        }
        catch {
            return null;
        }
    }
}

