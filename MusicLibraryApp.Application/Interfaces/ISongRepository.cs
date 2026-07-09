using MusicLibraryApp.Domain.Entities;

namespace MusicLibraryApp.Application.Interfaces
{
    public interface ISongRepository
    {
        Task<IEnumerable<Song>> GetAllAsync(string searchTerm = null, string sortBy = null);
        Task<Song?> GetByIdAsync(int id);
        Task AddAsync(Song song);
        Task UpdateAsync(Song song);
        Task DeleteAsync(int id);
    }
}