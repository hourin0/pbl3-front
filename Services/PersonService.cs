using System.Net.Http.Json;

namespace pbl3_front;
public class PersonService {
    public PersonService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Models.Person>?> GetPeopleAsync()
        => await _http.GetFromJsonAsync<List<Models.Person>>("api/person");

    public async Task DeleteAsync(string id)
        => await _http.DeleteAsync($"api/person/{id}");

    private readonly HttpClient _http;
}

