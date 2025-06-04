using System.Text.Json;
using System.Net.Http.Json;

namespace pbl3_front;
public class HomeService {
    public HomeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Models.LoginResult> ログイン(string id, string pass)
    {
        Models.LoginRequest request = new() {
            PoliceId = id,
            Password = pass
        };

        var result = await _http.PostAsJsonAsync(
            "api/auth/login",
            request
        );

        if (result.IsSuccessStatusCode) {
            var response = await result.Content
                .ReadFromJsonAsync<Models.LoginResponse>();
            // TODO: store info in localStorage
            return Models.LoginResult.Success;
        }
        else if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return Models.LoginResult.Failed;

        return Models.LoginResult.UnErr;
    }

    public async Task<int> 払わないレポート数()
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return 0;

        var status = Models.Report.Status.Closed;
        var unpaid = reports.Where(e =>
            e.TrangThai == status
        );

        return unpaid.Count();
    }

    public async Task<List<Models.Report>>
        最近のレポート()
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return new();

        var recent = reports
            .OrderByDescending(e => e.NgayLap)
            .Take(5)
            .ToList();

        return recent;
    }

    public async Task<List<Models.Report>?>
        人と乗り物でレポートサーチ(string person, string vehicle)
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return new();

        var filtered = reports.Where(r =>
            r.PersonId == person &&
            r.VehicleId == vehicle)
            .ToList();

        if (!filtered.Any())
            return null;

        return filtered;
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

    public async Task<int> レポートした乗り物数()
    {
        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>
            ("api/report");

        if (reports == null)
            return 0;

        var vehicles = reports.GroupBy(r => r.VehicleId);

        return vehicles.Count();
    }

    public async Task<List<Models.Report>?>
        SearchReportsByCCCDOrLicense(string? cccd, string? license)
    {
        try
        {
            var allReports = new List<Models.Report>();

            // Nếu cả hai đều được cung cấp
            if (!string.IsNullOrWhiteSpace(cccd) && !string.IsNullOrWhiteSpace(license))
            {
                // Lấy tất cả reports và lọc theo cả PersonId và VehicleId
                var reports = await _http.GetFromJsonAsync<List<Models.Report>>("api/report");
                if (reports != null)
                {
                    allReports = reports
                        .Where(r => r.PersonId != null && r.PersonId.Equals(cccd.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                   r.VehicleId != null && r.VehicleId.Equals(license.Trim(), StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
            }
            // Nếu chỉ có CCCD
            else if (!string.IsNullOrWhiteSpace(cccd))
            {
                var reportsByCccd = await _http.GetFromJsonAsync<List<Models.Report>>($"api/report/person/{cccd.Trim()}");
                if (reportsByCccd != null)
                {
                    allReports = reportsByCccd;
                }
            }
            // Nếu chỉ có biển số xe
            else if (!string.IsNullOrWhiteSpace(license))
            {
                var reports = await _http.GetFromJsonAsync<List<Models.Report>>("api/report");
                if (reports != null)
                {
                    allReports = reports
                        .Where(r => r.VehicleId != null && r.VehicleId.Equals(license.Trim(), StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
            }

            // Sắp xếp theo ngày lập giảm dần
            return allReports
                .OrderByDescending(r => r.NgayLap)
                .ToList();
        }
        catch (Exception ex)
        {
            // Log lỗi trong development
            Console.WriteLine($"Search error: {ex.Message}");
            return new List<Models.Report>();
        }
    }

    private readonly HttpClient _http;
};

