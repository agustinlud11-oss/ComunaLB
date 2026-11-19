using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace AppComuna.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _http;

        public AuthApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest req)
        {
            var res = await _http.PostAsJsonAsync("api/Auth/login", req);
            res.EnsureSuccessStatusCode();
            var auth = await res.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth?.Token != null)
            {
                SetBearer(auth.Token);
                await SecureStorage.SetAsync("jwt_token", auth.Token);
            }
            return auth;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
        {
            var res = await _http.PostAsJsonAsync("api/Auth/register", req);
            res.EnsureSuccessStatusCode();
            var auth = await res.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth?.Token != null)
            {
                SetBearer(auth.Token);
                await SecureStorage.SetAsync("jwt_token", auth.Token);
            }
            return auth;
        }

        public void SetBearer(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _http.DefaultRequestHeaders.Authorization = null;
                return;
            }
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<string?> GetSavedTokenAsync()
        {
            try { return await SecureStorage.GetAsync("jwt_token"); }
            catch { return null; }
        }
    }
}   