using System.Net.Http.Json;

namespace pbl3_front
{
    public class PoliceService
    {
        private readonly HttpClient _http;        public PoliceService(HttpClient http)
        {
            _http = http;
        }        public async Task<Models.Police?> GetPoliceByIdAsync(string policeId)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<Models.Police>($"api/police/{policeId}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PoliceService Error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Models.Police>> GetAllPoliceAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<Models.Police>>("api/police");
                return result ?? new List<Models.Police>();
            }
            catch
            {
                return new List<Models.Police>();
            }
        }
    }
}
