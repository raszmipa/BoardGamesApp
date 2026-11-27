using BoardGamesApp.Interfaces;
using BoardGamesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesApp.Data
{
    public class BoardGameRepositorySql : IBoardGameRepository
    {
        private readonly ApplicationDbContext _context;

        public BoardGameRepositorySql(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BoardGame>> GetAllAsync()
        {
            return await _context.BoardGames.ToListAsync();
        }

        public async Task<BoardGame?> GetByIdAsync(int id)
        {
            return await _context.BoardGames.FindAsync(id);
        }

        public async Task AddAsync(BoardGame game)
        {
            _context.BoardGames.Add(game);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BoardGame game)
        {
            var existingGame = await _context.BoardGames.FindAsync(game.Id);
            if (existingGame == null)
            {
                return;
            }

            existingGame.Title = game.Title;
            existingGame.Mechanic = game.Mechanic;
            existingGame.ReleaseYear = game.ReleaseYear;
            existingGame.Rating = game.Rating;
            existingGame.Description = game.Description;
            existingGame.PublisherId = game.PublisherId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var game = await _context.BoardGames.FindAsync(id);
            if (game != null)
            {
                _context.BoardGames.Remove(game);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BoardGames.AnyAsync(g => g.Id == id);
        }
    }
}