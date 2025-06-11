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
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/report?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>(url);

        if (reports == null)
            return 0;

        var status = Models.Report.Status.Open; // Sửa từ Closed thành Open
        var unpaid = reports.Where(e =>
            e.TrangThai == status
        );

        return unpaid.Count();
    }

    public async Task<List<Models.Report>>
        最近のレポート()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/report?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>(url);

        if (reports == null)
            return new();

        var recent = reports
            .OrderByDescending(e => e.NgayLap)
            .Take(5)
            .ToList();

        return recent;
    }

    public async Task<List<Models.ReportVio>?>
        人と乗り物でレポートサーチ(string person, string vehicle)
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/reportinfo?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.ReportInfo>>(url);

        if (reports == null)
            return new();

        var r = Models.ReportVio.GroupReports(reports);

        var filtered = r.Where(r =>
            r.PersonId == person &&
            r.VehicleId == vehicle)
            .ToList();

        if (!filtered.Any())
            return null;

        return filtered;
    }

    public async Task<int> 今月のレポート数()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/report?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>(url);

        if (reports == null)
            return 0;

        var this_month = reports.Where(e =>
            e.NgayLap.Month == DateTime.Today.Month
        );

        return this_month.Count();
    }

    public async Task<int> レポートした乗り物数()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/report?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>(url);

        if (reports == null)
            return 0;

        var vehicles = reports.GroupBy(r => r.VehicleId);

        return vehicles.Count();
    }

    public async Task<decimal> 総罰金額()
    {
        // Add timestamp to bypass cache
        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        var url = $"api/report?_t={timestamp}";

        var reports = await _http.GetFromJsonAsync
            <List<Models.Report>>(url);

        if (reports == null)
            return 0;

        // Chỉ tính tổng tiền phạt của các biên bản chưa nộp phạt (Status.Open)
        return reports
            .Where(r => r.TrangThai == Models.Report.Status.Open)
            .Sum(r => r.TongPhat);
    }

    private readonly HttpClient _http;
};

