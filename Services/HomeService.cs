using System.Net.Http.Json;

namespace pbl3_front;
public class HomeService {
    public HomeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<int> 今月のレポート数()
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return 0;

        var this_month = reports.Where(e =>
            e.NgayLap.Month == DateTime.Today.Month
        );

        return this_month.Count();
    }

    public async Task<int> 今月のレポートした乗り物数()
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return 0;

        var vehicles = reports.GroupBy(r => r.VehicleId);

        return vehicles.Count();
    }

    private readonly HttpClient _http;
};

