using System.Net.Http.Json;

namespace pbl3_front;
public class ViolationService {
    public ViolationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Violation>?> GetViolationsAsync()
        => await _http.GetFromJsonAsync<List<Models.Violation>>
            ("api/violation");

    private readonly HttpClient _http;
}

