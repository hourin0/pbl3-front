using System.Net.Http.Json;
using pbl3_front.Models;

namespace pbl3_front.Services;

public class VehicleService
{
    private readonly HttpClient _http;

    public VehicleService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Vehicle>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Vehicle>>("api/vehicle");

    public async Task<Models.Vehicle?> GetByIdAsync(string id)
        => await _http.GetFromJsonAsync<Models.Vehicle>($"api/vehicle/{id}");

    public async Task<Models.Vehicle> CreateAsync(Models.Vehicle vehicle)
    {
        var response = await _http.PostAsJsonAsync("api/vehicle", vehicle);
        return await response.Content.ReadFromJsonAsync<Models.Vehicle>() ?? vehicle;
    }

    public async Task<Models.Vehicle> UpdateAsync(Models.Vehicle vehicle)
    {
        var response = await _http.PutAsJsonAsync($"api/vehicle/{vehicle.Id}", vehicle);
        return await response.Content.ReadFromJsonAsync<Models.Vehicle>() ?? vehicle;
    }

    public async Task DeleteAsync(string id)
        => await _http.DeleteAsync($"api/vehicle/{id}");

    public async Task<List<Models.Vehicle>> SearchAsync(string searchTerm)
    {
        var vehicles = await GetAsync();
        if (vehicles == null) return new List<Models.Vehicle>();

        searchTerm = searchTerm.ToLower();
        return vehicles.Where(v => 
            v.Id.ToLower().Contains(searchTerm) ||
            (v.Owner?.HoTen?.ToLower().Contains(searchTerm) ?? false)
        ).ToList();
    }
}
