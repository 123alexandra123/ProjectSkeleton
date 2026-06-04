// repository scoruri mari: citire si scriere json asincron pe disc
using System.Text.Json;

namespace TheAdventure.Persistence;

public sealed class HighScoreRepository : IDisposable
{
    private readonly string                _filePath;
    private readonly List<HighScoreEntry>  _entries;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public HighScoreRepository(string filePath)
    {
        _filePath = filePath;
        _entries  = LoadSync();
    }

    public void AddScore(int score)
    {
        if (score <= 0) return;
        _entries.Add(new HighScoreEntry(score, DateTime.UtcNow));
        SaveSync();
    }

    public int GetHighScore()
        => _entries.Count > 0 ? _entries.Max(e => e.Score) : 0;

    public IReadOnlyList<HighScoreEntry> GetTopScores(int count)
        => _entries.OrderByDescending(e => e.Score).Take(count).ToList();

    public async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(_entries, JsonOpts);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public static async Task<HighScoreRepository> LoadAsync(string filePath)
    {
        var repo = new HighScoreRepository(filePath);
        if (File.Exists(filePath))
        {
            try
            {
                var json    = await File.ReadAllTextAsync(filePath);
                var entries = JsonSerializer.Deserialize<List<HighScoreEntry>>(json, JsonOpts);
                if (entries != null)
                {
                    repo._entries.Clear();
                    repo._entries.AddRange(entries);
                }
            }
            catch { }
        }
        return repo;
    }

    private List<HighScoreEntry> LoadSync()
    {
        if (!File.Exists(_filePath)) return [];
        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<HighScoreEntry>>(json, JsonOpts) ?? [];
        }
        catch { return []; }
    }

    private void SaveSync()
    {
        var json = JsonSerializer.Serialize(_entries, JsonOpts);
        File.WriteAllText(_filePath, json);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        SaveSync();
    }
}
