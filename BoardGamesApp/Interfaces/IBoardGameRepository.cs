using BoardGamesApp.Models;

namespace BoardGamesApp.Interfaces
{
    public interface IBoardGameRepository
    {
        Task<List<BoardGame>> GetAllAsync();
        Task<BoardGame?> GetByIdAsync(int id);
        Task AddAsync(BoardGame game);
        Task UpdateAsync(BoardGame game);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}