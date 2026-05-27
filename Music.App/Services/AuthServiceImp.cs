using Blazored.LocalStorage;
using Music.App.Interfaces;
using Music.App.Models.Auth;
using Music.App.Models.Backend;
using System.Net.Http.Json;
using System.Text.Json;

namespace Music.App.Services
{
    public class AuthServiceImp(HttpClient http, ILocalStorageService localStorage) : IAuthService
    {
        private const string TokenKey = "auth_token";
        private const string UserKey = "auth_user";
        
        public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/auth/register", request);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);

                if (result?.Success == true && result.Data is not null)
                    await PersistSessionAsync(result.Data);

                return result ?? Fail<AuthResponse>("Sin respuesta del servidor.");
            }
            catch (Exception ex)
            {
                return Fail<AuthResponse>(ex.Message);
            }
        }
        
        public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/auth/login", request);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);

                if (result?.Success == true && result.Data is not null)
                    await PersistSessionAsync(result.Data);

                return result ?? Fail<AuthResponse>("Sin respuesta del servidor.");
            }
            catch (Exception ex)
            {
                return Fail<AuthResponse>(ex.Message);
            }
        }
        
        public async Task LogoutAsync()
        {
            await localStorage.RemoveItemAsync(TokenKey);
            await localStorage.RemoveItemAsync(UserKey);
            http.DefaultRequestHeaders.Authorization = null;
        }
        
        public async Task<bool> IsAuthenticatedAsync()
        {
            var token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token)) return false;
            
            var user = await GetCurrentUserAsync();

            if (user is null) 
                return false;

            if (user.ExpiresAt <= DateTime.UtcNow)
            {
                await LogoutAsync();
                return false;
            }

            return true;
        }

        public async Task<string?> GetTokenAsync()
            => await localStorage.GetItemAsync<string>(TokenKey);

        public async Task<AuthResponse?> GetCurrentUserAsync()
            => await localStorage.GetItemAsync<AuthResponse>(UserKey);

        public async Task SetAuthHeaderAsync()
        {
            var token = await GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        // ── Private ───────────────────────────────────────────────────────────────
        private async Task PersistSessionAsync(AuthResponse data)
        {
            await localStorage.SetItemAsync(TokenKey, data.Token);
            await localStorage.SetItemAsync(UserKey, data);
            http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", data.Token);
        }

        private static ApiResponse<T> Fail<T>(string msg) =>
            new() { Success = false, Message = msg };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
