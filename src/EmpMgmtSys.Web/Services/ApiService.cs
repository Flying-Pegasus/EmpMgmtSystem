using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;

namespace EmpMgmtSys.Web.Services;

public interface IApiService
{
    Task<T?> GetAsync<T>(string url);
    Task<HttpResponseMessage> PostAsync<T>(string url, T data);
    Task<HttpResponseMessage> PutAsync<T>(string url, T data);
    Task<HttpResponseMessage> DeleteAsync(string url);
}

public class ApiService : IApiService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public ApiService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    private async Task SetAuthHeader()
    {
        var token = await _localStorage.GetItemAsStringAsync("authToken");
        if (!string.IsNullOrEmpty(token))
        {
            token = token.Trim('"');
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        await SetAuthHeader();
        var response = await _http.GetAsync(url);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<T>();
        return default;
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
    {
        await SetAuthHeader();
        return await _http.PostAsJsonAsync(url, data);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(string url, T data)
    {
        await SetAuthHeader();
        return await _http.PutAsJsonAsync(url, data);
    }

    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        await SetAuthHeader();
        return await _http.DeleteAsync(url);
    }
}
