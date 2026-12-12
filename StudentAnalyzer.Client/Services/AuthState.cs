using System.Text.Json;
using Microsoft.JSInterop;
using StudentAnalyzer.Client.Models;

namespace StudentAnalyzer.Client.Services;

public class AuthState(IJSRuntime js)
{
    private const string Key = "sa_auth";
    private bool _loaded;

    public AuthResponse? Current { get; private set; }
    public bool IsLoggedIn => Current != null;
    public string Role => Current?.Role ?? "";
    public string? Token => Current?.Token;
    public bool IsStaff => Role is "Admin" or "Teacher";
    public event Action? Changed;

    public async Task InitAsync()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (!string.IsNullOrEmpty(json)) Current = JsonSerializer.Deserialize<AuthResponse>(json);
        }
        catch { /* storage unavailable: stay logged out */ }
        Changed?.Invoke();
    }

    public async Task LoginAsync(AuthResponse r)
    {
        Current = r;
        try { await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(r)); } catch { }
        Changed?.Invoke();
    }

    public async Task LogoutAsync()
    {
        Current = null;
        try { await js.InvokeVoidAsync("localStorage.removeItem", Key); } catch { }
        Changed?.Invoke();
    }
}
