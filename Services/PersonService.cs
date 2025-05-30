using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace pbl3_front;
public class PersonService {
    public PersonService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Person>?> GetAsync()
        => await _http.GetFromJsonAsync<List<Models.Person>>("api/person");

    public async Task<List<Models.Person>?> SearchAsync(string arg)
    {
        var list = await GetAsync();

        if (list == null)
            return new List<Models.Person>();

        string what = arg.ToLower();
        return list.Where(p =>
            p.HoTen.ToLower().Contains(what) ||
            p.CCCD.Contains(what)).ToList();
    }

    public async Task<Models.Person?> GetAsync(string id)
        => await _http.GetFromJsonAsync<Models.Person>($"api/person/{id}");

    public async Task<PersonDetails?> GetDetailsAsync(string cccd)
    {
        try {
            return await _http.GetFromJsonAsync<PersonDetails>($"api/search/person/details/{cccd}");
        }
        catch {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Models.Person person)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/person", person);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }    public async Task<bool> UpdateAsync(Models.Person person, string originalCCCD = "")
    {
        try
        {
            // Nếu có originalCCCD và nó khác với CCCD hiện tại, sử dụng originalCCCD trong URL
            string cccdForUrl = !string.IsNullOrEmpty(originalCCCD) && originalCCCD != person.CCCD 
                ? originalCCCD 
                : person.CCCD;
                
            var response = await _http.PutAsJsonAsync($"api/person/{cccdForUrl}", person);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task DeleteAsync(string id)
        => await _http.DeleteAsync($"api/person/{id}");

    private readonly HttpClient _http;

    public class PersonDetails
    {
        public string CCCD { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string SDT { get; set; } = string.Empty;
        public List<VehicleInfo> Vehicles { get; set; } = new();
    }

    public class VehicleInfo
    {
        public string Id { get; set; } = string.Empty;
        public string? BrandName { get; set; }
        public string? TypeName { get; set; }
    }
}

