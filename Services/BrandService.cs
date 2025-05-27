using System.Net.Http.Json;
using pbl3_front.Models;

namespace pbl3_front.Services;

public class BrandService
{
    private readonly HttpClient _http;

    public BrandService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Brand>?> GetAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<Brand>>("api/brand");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching brands: {ex.Message}");
            return new List<Brand>();
        }
    }

    public async Task<Brand?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Brand>($"api/brand/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching brand: {ex.Message}");
            return null;
        }
    }

    public async Task DeleteAsync(int id)
    {
        await _http.DeleteAsync($"api/brand/{id}");
    }

    public async Task UpdateAsync(Brand brand)
    {
        await _http.PutAsJsonAsync($"api/brand/{brand.Id}", brand);
    }

    public async Task CreateAsync(Brand brand)
    {
        await _http.PostAsJsonAsync("api/brand", brand);
    }
}
