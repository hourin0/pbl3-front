using Microsoft.JSInterop;
using System.Text;
using System.Text.Json;

namespace pbl3_front;

public class AuthService
{
    public AuthService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        // Simple authentication for police officers
        if (username == "canbo" && password == "123456")
        {
            var userInfo = new Models.LoginResponse
            {
                HoTen = username,
                LoginTime = DateTime.Now,
                ExpirationTime = DateTime.Now.AddHours(8) // 8 hour session
            };

            // Create a simple token (in real app, use proper JWT)
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{DateTime.Now.Ticks}"));
            await SetLocalStorage(token, userInfo);
            return true;
        }

        return false;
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

            var userInfoJson = await _jsRuntime.InvokeAsync<string>(
                "localStorage.getItem",
                UserInfoKey
            );

            if (string.IsNullOrEmpty(token)
            || string.IsNullOrEmpty(userInfoJson))
                return false;

            var userInfo = JsonSerializer.Deserialize
                <Models.LoginResponse>(userInfoJson);
            if (userInfo == null || DateTime.Now > userInfo.ExpirationTime) {
                await LogoutAsync();
                return false;
            }

            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<Models.LoginResponse?> GetCurrentUserAsync()
    {
        try {
            var userInfoJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UserInfoKey);
            if (string.IsNullOrEmpty(userInfoJson))
                return null;

            var userInfo = JsonSerializer.Deserialize<Models.LoginResponse>(userInfoJson);
            if (userInfo == null || DateTime.Now > userInfo.ExpirationTime) {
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
    }

    private readonly IJSRuntime _jsRuntime;
    private const string TokenKey = "auth_token";
    private const string UserInfoKey = "user_info";
}

