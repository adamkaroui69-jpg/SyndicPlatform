using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Syndic.MobileApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://localhost:7001/api";

    public ApiService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var loginData = new { Email = email, Password = password };
        var json = JsonSerializer.Serialize(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{BaseUrl}/auth/login", content);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(result);
            var token = document.RootElement.GetProperty("accessToken").GetString();
            var refreshToken = document.RootElement.GetProperty("refreshToken").GetString();

            if (token != null && refreshToken != null)
            {
                await SecureStorage.SetAsync("auth_token", token);
                await SecureStorage.SetAsync("refresh_token", refreshToken);
                return true;
            }
        }
        return false;
    }

    public async Task<string?> GetSecureDataAsync(string endpoint)
    {
        var token = await SecureStorage.GetAsync("auth_token");
        if (string.IsNullOrEmpty(token)) return null;

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.GetAsync($"{BaseUrl}/{endpoint}");

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadAsStringAsync();

        return null;
    }

    public void Logout()
    {
        SecureStorage.Remove("auth_token");
        SecureStorage.Remove("refresh_token");
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}
