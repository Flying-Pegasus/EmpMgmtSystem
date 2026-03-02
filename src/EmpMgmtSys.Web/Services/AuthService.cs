using System.Net.Http.Json;
using Blazored.LocalStorage;
using EmpMgmtSys.Core.DTOs;
using Microsoft.AspNetCore.Components.Authorization;

namespace EmpMgmtSys.Web.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> Login(LoginDto loginDto);
    Task<bool> Register(RegisterDto registerDto);
    Task Logout();
}

public class AuthService : IAuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(HttpClient http, ILocalStorageService localStorage, AuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<AuthResponseDto?> Login(LoginDto loginDto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", loginDto);
        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        if (result != null)
        {
            await _localStorage.SetItemAsStringAsync("authToken", result.Token);
            await _localStorage.SetItemAsStringAsync("userName", result.FullName);
            await _localStorage.SetItemAsStringAsync("userRole", result.Role);
            await _localStorage.SetItemAsync("userId", result.UserId);
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserAuthentication(result.Token);
        }
        return result;
    }

    public async Task<bool> Register(RegisterDto registerDto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", registerDto);
        return response.IsSuccessStatusCode;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("userName");
        await _localStorage.RemoveItemAsync("userRole");
        await _localStorage.RemoveItemAsync("userId");
        ((CustomAuthStateProvider)_authStateProvider).NotifyUserLogout();
    }
}
