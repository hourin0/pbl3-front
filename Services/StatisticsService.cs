using System.Net.Http.Json;
using pbl3_front.Models;

namespace pbl3_front.Services;

public class StatisticsService
{
    private readonly HttpClient _http;

    public StatisticsService(HttpClient http)
    {
        _http = http;
    }

    public async Task<StatisticsSummary?> GetSummaryAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<StatisticsSummary>("api/statistics/summary");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching statistics summary: {ex.Message}");
            return new StatisticsSummary();
        }
    }
}
