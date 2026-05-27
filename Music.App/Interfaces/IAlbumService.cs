using Music.App.Models.Albums;
using Music.App.Models.Backend;

namespace Music.App.Interfaces
{
    public interface IAlbumService
    {
        Task<ApiResponse<List<AlbumDto>>> GetAllAsync();
        Task<ApiResponse<AlbumDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<AlbumDto>> CreateAsync(CreateAlbumRequest request);
        Task<ApiResponse<AlbumDto>> UpdateAsync(Guid id, UpdateAlbumRequest request);
        Task<ApiResponse<string>> DeleteAsync(Guid id);
    }
}
