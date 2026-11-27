using System.Text.Json;
using BoardGamesApp.Interfaces;
using BoardGamesApp.Models;

namespace BoardGamesApp.Data
{
    public class PublisherRepositoryFile : IPublisherRepository
    {
        private readonly string _filePath;
        private readonly string _gamesFilePath;
        private static readonly SemaphoreSlim _lock = new(1, 1);
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public PublisherRepositoryFile(IWebHostEnvironment environment)
        {
            string directory = Path.Combine(environment.ContentRootPath, "DataFiles");
            Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "publishers.json");
            _gamesFilePath = Path.Combine(directory, "boardgames.json");

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }

            if (!File.Exists(_gamesFilePath))
            {
                File.WriteAllText(_gamesFilePath, "[]");
            }
        }

        private async Task<List<Publisher>> ReadUnlockedAsync()
        {
            string json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Publisher>>(json, _jsonOptions) ?? new List<Publisher>();
        }

        private async Task WriteUnlockedAsync(List<Publisher> publishers)
        {
            string json = JsonSerializer.Serialize(publishers, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<Publisher>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var publishers = await ReadUnlockedAsync();
                string gamesJson = await File.ReadAllTextAsync(_gamesFilePath);
                var games = JsonSerializer.Deserialize<List<BoardGame>>(gamesJson, _jsonOptions) ?? new List<BoardGame>();

                foreach (var publisher in publishers)
                {
                    publisher.BoardGames = games.Where(g => g.PublisherId == publisher.Id).ToList();
                }

                return publishers;
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<Publisher?> GetByIdAsync(int id)
        {
            await _lock.WaitAsync();
            try
            {
                var publishers = await ReadUnlockedAsync();
                return publishers.FirstOrDefault(p => p.Id == id);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task AddAsync(Publisher publisher)
        {
            await _lock.WaitAsync();
            try
            {
                var publishers = await ReadUnlockedAsync();
                publisher.Id = publishers.Count == 0 ? 1 : publishers.Max(p => p.Id) + 1;
                publishers.Add(publisher);
                await WriteUnlockedAsync(publishers);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task UpdateAsync(Publisher publisher)
        {
            await _lock.WaitAsync();
            try
            {
                var publishers = await ReadUnlockedAsync();
                var existingPublisher = publishers.FirstOrDefault(p => p.Id == publisher.Id);
                if (existingPublisher == null)
                {
                    return;
                }

                existingPublisher.Name = publisher.Name;
                existingPublisher.Country = publisher.Country;
                existingPublisher.FoundedYear = publisher.FoundedYear;
                existingPublisher.Website = publisher.Website;
                existingPublisher.Description = publisher.Description;

                await WriteUnlockedAsync(publishers);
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
                var publishers = await ReadUnlockedAsync();
                var publisher = publishers.FirstOrDefault(p => p.Id == id);
                if (publisher == null)
                {
                    return;
                }

                string gamesJson = await File.ReadAllTextAsync(_gamesFilePath);
                var games = JsonSerializer.Deserialize<List<BoardGame>>(gamesJson, _jsonOptions) ?? new List<BoardGame>();

                foreach (var game in games)
                {
                    if (game.PublisherId == id)
                    {
                        game.PublisherId = null;
                    }
                }

                string updatedGamesJson = JsonSerializer.Serialize(games, _jsonOptions);
                await File.WriteAllTextAsync(_gamesFilePath, updatedGamesJson);

                publishers.Remove(publisher);
                await WriteUnlockedAsync(publishers);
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
                var publishers = await ReadUnlockedAsync();
                return publishers.Any(p => p.Id == id);
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}