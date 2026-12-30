using ArtistHub.Web.Models;

namespace ArtistHub.Web.Interfaces
{
    public interface IArtistRepository
    {
        Task<IReadOnlyList<Artist>> GetAllAsync();
        Task<Artist?> GetAsync(Guid id);
        Task SaveAsync(Artist artist);
        Task DeleteAsync(Guid id);
    }
}
