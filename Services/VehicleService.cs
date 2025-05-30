using System.Net.Http.Json;

namespace pbl3_front;
public class VehicleService {
    public VehicleService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Vehicle>?> GetAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<Models.Vehicle>>("api/vehicle");
        }
        catch
        {
            return new List<Models.Vehicle>();
        }
    }

    public async Task<Models.Vehicle?> GetAsync(string id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Models.Vehicle>($"api/vehicle/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Models.Vehicle>?> GetByOwnerAsync(string ownerId)
    {
        try
        {
            var vehicles = await GetAsync();
            return vehicles?.Where(v => v.OwnerId == ownerId).ToList() ?? new List<Models.Vehicle>();
        }
        catch
        {
            return new List<Models.Vehicle>();
        }
    }

    public async Task<bool> CreateAsync(Models.Vehicle vehicle)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/vehicle", vehicle);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }    public async Task<bool> UpdateAsync(Models.Vehicle vehicle, string originalId = "")
    {
        try
        {
            // Nếu có originalId và nó khác với ID hiện tại, sử dụng originalId trong URL
            string idForUrl = !string.IsNullOrEmpty(originalId) && originalId != vehicle.Id 
                ? originalId 
                : vehicle.Id;
                
            var response = await _http.PutAsJsonAsync($"api/vehicle/{idForUrl}", vehicle);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(string id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/vehicle/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public class VehicleDetail
    {
        public string Id { get; set; } = string.Empty;
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
    }

    private readonly HttpClient _http;
}
