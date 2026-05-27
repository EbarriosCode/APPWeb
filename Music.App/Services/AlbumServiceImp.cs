using Music.App.Interfaces;
using Music.App.Models.Albums;
using Music.App.Models.Backend;
using System.Net.Http.Json;
using System.Text.Json;

namespace Music.App.Services
{
    public class AlbumServiceImp: IAlbumService
    {
        private readonly HttpClient _httpClient ;
        private readonly IAuthService _authService;
        private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };        

        public AlbumServiceImp(HttpClient http, IAuthService authService)
        {
            this._httpClient = http;
            this._authService = authService;
        }

        public async Task<ApiResponse<List<AlbumDto>>> GetAllAsync()
        {
            try
            {
                var result = await this._httpClient.GetFromJsonAsync<ApiResponse<List<AlbumDto>>>("api/albums", Opts);

                return result ?? Fail<List<AlbumDto>>("Sin respuesta.");
            }
            catch (Exception ex) 
            { 
                return Fail<List<AlbumDto>>(ex.Message); 
            }
        }
        
        public async Task<ApiResponse<AlbumDto>> GetByIdAsync(Guid id)
        {
            try
            {
                var result = await this._httpClient.GetFromJsonAsync<ApiResponse<AlbumDto>>($"api/albums/{id}", Opts);

                return result ?? Fail<AlbumDto>("Sin respuesta.");
            }
            catch (Exception ex) 
            { 
                return Fail<AlbumDto>(ex.Message); 
            }
        }
        
        public async Task<ApiResponse<AlbumDto>> CreateAsync(CreateAlbumRequest request)
        {
            try
            {
                await this._authService.SetAuthHeaderAsync();
                var response = await this._httpClient.PostAsJsonAsync("api/albums", request);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AlbumDto>>(Opts);

                return result ?? Fail<AlbumDto>("Sin respuesta.");
            }
            catch (Exception ex) 
            { 
                return Fail<AlbumDto>(ex.Message); 
            }
        }
        
        public async Task<ApiResponse<AlbumDto>> UpdateAsync(Guid id, UpdateAlbumRequest request)
        {
            try
            {
                await this._authService.SetAuthHeaderAsync();
                var response = await this._httpClient.PutAsJsonAsync($"api/albums/{id}", request);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AlbumDto>>(Opts);

                return result ?? Fail<AlbumDto>("Sin respuesta.");
            }
            catch (Exception ex) 
            { 
                return Fail<AlbumDto>(ex.Message); 
            }
        }
        
        public async Task<ApiResponse<string>> DeleteAsync(Guid id)
        {
            try
            {
                await this._authService.SetAuthHeaderAsync();
                var response = await this._httpClient.DeleteAsync($"api/albums/{id}");
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>(Opts);

                return result ?? Fail<string>("Sin respuesta.");
            }
            catch (Exception ex) 
            { 
                return Fail<string>(ex.Message); 
            }
        }

        private static ApiResponse<T> Fail<T>(string msg) =>
            new() { Success = false, Message = msg };
    }
}
