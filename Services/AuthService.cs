using System.Text.Json;
using System.Net.Http.Json;
using System.Net;
using Microsoft.JSInterop;

namespace pbl3_front;

public class AuthService
{
    public event Action? OnAuthStateChanged;

    public AuthService(IJSRuntime jsRuntime, HttpClient http)
    {
        _jsRuntime = jsRuntime;
        _http = http;
    }

    public async Task<Models.LoginResult> LoginAsync(string id, string pass)
    {
        var request = new Models.LoginRequest {
            PoliceId = id,
            Password = pass
        };

        try {
            var result = await _http.PostAsJsonAsync(
                "api/auth/login",
                request
            );

            if (!result.IsSuccessStatusCode)
                return result.StatusCode == HttpStatusCode.Unauthorized
                    ? Models.LoginResult.UnErr
                    : Models.LoginResult.UnErr;

            var response = await result.Content
                .ReadFromJsonAsync<Models.LoginResponse>();
            if (response == null)
                return Models.LoginResult.UnErr;

            await SetLocalStorage(response.Token, response);
            OnAuthStateChanged?.Invoke();
            return Models.LoginResult.Success;
        } catch {
            return Models.LoginResult.UnErr;
        }
    }

    public async Task SetLocalStorage(string token, Models.LoginResponse user)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem",
            UserInfoKey,
            JsonSerializer.Serialize(user)
        );
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        try {
            var token = await _jsRuntime.InvokeAsync<string>(
                "localStorage.getItem",
                TokenKey
            );

            var user = await GetCurrentUserAsync();

            if (string.IsNullOrEmpty(token)
            || user == null)
                return false;

            if (SessionExpired(user)) {
                await LogoutAsync();
                return false;
            }

            return true;
        }
        catch {
            return false;
        }
    }

    public bool SessionExpired(Models.LoginResponse inf)
        => DateTime.Now > inf.ExpirationTime;

    public async Task<Models.LoginResponse?> GetCurrentUserAsync()
    {
        try {
            var userInfoJson = await _jsRuntime
                .InvokeAsync<string>(
                    "localStorage.getItem",
                    UserInfoKey
                );

            if (string.IsNullOrEmpty(userInfoJson))
                return null;

            var userInfo = JsonSerializer
                .Deserialize<Models.LoginResponse>(userInfoJson);

            if (userInfo == null || SessionExpired(userInfo)) {
                await LogoutAsync();
                return null;
            }

            return userInfo;
        }
        catch {
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserInfoKey);
        OnAuthStateChanged?.Invoke();
    }

    private readonly IJSRuntime _jsRuntime;
    private readonly HttpClient _http;
    private const string TokenKey = "auth_token";
    private const string UserInfoKey = "user_info";
}

