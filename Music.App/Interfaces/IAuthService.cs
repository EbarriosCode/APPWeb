using Music.App.Models.Auth;
using Music.App.Models.Backend;

namespace Music.App.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
        Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
        Task<bool> IsAuthenticatedAsync();
        Task<string?> GetTokenAsync();
        Task<AuthResponse?> GetCurrentUserAsync();
        Task SetAuthHeaderAsync();
        Task LogoutAsync();
    }
}
