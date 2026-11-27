using System.Text.Json;
using BoardGamesApp.Interfaces;
using BoardGamesApp.Models;

namespace BoardGamesApp.Data
{
    public class BoardGameRepositoryFile : IBoardGameRepository
    {
        private readonly string _filePath;
        private static readonly SemaphoreSlim _lock = new(1, 1);
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public BoardGameRepositoryFile(IWebHostEnvironment environment)
        {
            string directory = Path.Combine(environment.ContentRootPath, "DataFiles");
            Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "boardgames.json");

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        private async Task<List<BoardGame>> ReadUnlockedAsync()
        {
            string json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<BoardGame>>(json, _jsonOptions) ?? new List<BoardGame>();
        }

        private async Task WriteUnlockedAsync(List<BoardGame> games)
        {
            string json = JsonSerializer.Serialize(games, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<BoardGame>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                return await ReadUnlockedAsync();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<BoardGame?> GetByIdAsync(int id)
        {
            await _lock.WaitAsync();
            try
            {
                var games = await ReadUnlockedAsync();
                return games.FirstOrDefault(g => g.Id == id);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task AddAsync(BoardGame game)
        {
            await _lock.WaitAsync();
            try
            {
                var games = await ReadUnlockedAsync();
                game.Id = games.Count == 0 ? 1 : games.Max(g => g.Id) + 1;
                games.Add(game);
                await WriteUnlockedAsync(games);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task UpdateAsync(BoardGame game)
        {
            await _lock.WaitAsync();
            try
            {
                var games = await ReadUnlockedAsync();
                var existing = games.FirstOrDefault(g => g.Id == game.Id);
                if (existing == null)
                {
                    return;
                }

                existing.Title = game.Title;
                existing.Mechanic = game.Mechanic;
                existing.ReleaseYear = game.ReleaseYear;
                existing.Rating = game.Rating;
                existing.Description = game.Description;
                existing.PublisherId = game.PublisherId;

                await WriteUnlockedAsync(games);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task DeleteAsync(int id)
        {
            await _lock.WaitAsync();
            try
            {
                var games = await ReadUnlockedAsync();
                var game = games.FirstOrDefault(g => g.Id == id);
                if (game != null)
                {
                    games.Remove(game);
                    await WriteUnlockedAsync(games);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            await _lock.WaitAsync();
            try
            {
                var games = await ReadUnlockedAsync();
                return games.Any(g => g.Id == id);
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}