using Microsoft.EntityFrameworkCore;
using MusicLibraryApp.Application.Interfaces;
using MusicLibraryApp.Domain.Entities;
using MusicLibraryApp.Infrastructure.Data;

namespace MusicLibraryApp.Infrastructure.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusicLibraryDbContext _context;

        public SongRepository(MusicLibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Song>> GetAllAsync(string searchTerm = null, string sortBy = null)
        {
            var query = _context.Songs.AsQueryable();

            
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Title.Contains(searchTerm) || s.Artist.Contains(searchTerm));
            }

            
            query = sortBy switch
            {
                "Title" => query.OrderBy(s => s.Title),
                "Artist" => query.OrderBy(s => s.Artist),
                "Duration" => query.OrderBy(s => s.DurationInSeconds),
                _ => query.OrderByDescending(s => s.Id) 
            };

            return await query.ToListAsync();
        }

        public async Task<Song?> GetByIdAsync(int id)
        {
            return await _context.Songs.FindAsync(id);
        }

        public async Task AddAsync(Song song)
        {
            await _context.Songs.AddAsync(song);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Song song)
        {
            _context.Songs.Update(song);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var song = await _context.Songs.FindAsync(id);
            if (song != null)
            {
                _context.Songs.Remove(song);
                await _context.SaveChangesAsync();
            }
        }
    }
}