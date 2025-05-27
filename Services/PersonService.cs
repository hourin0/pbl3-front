using System.Net.Http.Json;

namespace pbl3_front.Services;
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

    public async Task<Models.Person?> GetByIdAsync(string id)
        => await _http.GetFromJsonAsync<Models.Person>($"api/person/{id}");

    public async Task CreateAsync(Models.Person person)
        => await _http.PostAsJsonAsync("api/person", person);

    public async Task UpdateAsync(Models.Person person)
        => await _http.PutAsJsonAsync($"api/person/{person.CCCD}", person);

    public async Task DeleteAsync(string id)
        => await _http.DeleteAsync($"api/person/{id}");

    private readonly HttpClient _http;
}

