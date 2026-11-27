using BoardGamesApp.Interfaces;
using BoardGamesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesApp.Data
{
    public class PublisherRepositorySql : IPublisherRepository
    {
        private readonly ApplicationDbContext _context;

        public PublisherRepositorySql(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Publisher>> GetAllAsync()
        {
            return await _context.Publishers
                .Include(p => p.BoardGames)
                .ToListAsync();
        }

        public async Task<Publisher?> GetByIdAsync(int id)
        {
            return await _context.Publishers
                .Include(p => p.BoardGames)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Publisher publisher)
        {
            var existingPublisher = await _context.Publishers.FindAsync(publisher.Id);
            if (existingPublisher == null)
            {
                return;
            }

            existingPublisher.Name = publisher.Name;
            existingPublisher.Country = publisher.Country;
            existingPublisher.FoundedYear = publisher.FoundedYear;
            existingPublisher.Website = publisher.Website;
            existingPublisher.Description = publisher.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.BoardGames)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publisher != null)
            {
                foreach (var game in publisher.BoardGames)
                {
                    game.PublisherId = null;
                }

                _context.Publishers.Remove(publisher);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Publishers.AnyAsync(p => p.Id == id);
        }
    }
}