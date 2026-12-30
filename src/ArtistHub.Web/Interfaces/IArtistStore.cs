using ArtistHub.Web.Models;

namespace ArtistHub.Web.Interfaces
{
    public interface IArtistStore
    {
        Task<List<Artist>> GetAllAsync();
        Task AddAsync(Artist artist);
        Task UpdateAsync(Artist artist);
        Task DeleteAsync(Guid guid);
    }
}
