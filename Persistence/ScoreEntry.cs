// inregistrare scor: scorul obtinut si momentul realizarii
namespace TheAdventure.Persistence;

public sealed record HighScoreEntry(int Score, DateTime AchievedAt);
