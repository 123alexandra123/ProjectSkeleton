# Dungeon Escape

Dungeon Escape is a top-down 2D puzzle-action game built in C# (.NET 10) using Silk.NET as a raw SDL2 wrapper — no game engine used. The player navigates three increasingly difficult dungeons (a sunlit forest, an underground cave, and a night castle), collecting coins and a key before escaping through the exit door. Enemies patrol each level and cost a life on contact. Score is accumulated by collecting coins and completing levels, and the all-time high score is saved to disk between sessions.

## How to play

| Input | Action |
|---|---|
| WASD / Arrow Keys | Move player |
| Enter | Confirm (start, next level, retry) |
| Escape | Quit |

- Collect **all coins** on the level, then pick up the **key**
- Reach the **door** to advance to the next level
- Avoid **enemies** — each hit costs one life (3 lives per level)
- Complete all 3 levels to win!

## Build & Run

```bash
git clone <your-fork-url>
cd ProjectSkeleton
dotnet run
```

Requires **.NET 10 SDK**. High scores are saved to `%AppData%\TheAdventure\highscores.json`.

## Screenshots

![Main Menu](Screenshots/image.png)
*Main menu — Level 1 (Forest)*

![Level 1 Gameplay](Screenshots/image2.png)
*Level 1 — sunlit forest with purple slimes, coins and key*

![Level 1 Done](Screenshots/image3.png)
*Level 1 complete screen*

![Level 2 Gameplay](Screenshots/image4.png)
*Level 2 — underground cave with fire slimes*

![Level 2 Done](Screenshots/image5.png)
*Level 2 complete screen*

![Level 3 Gameplay](Screenshots/image6.png)
*Level 3 — night castle with bees (hardest level)*

![Game Over](Screenshots/image_gameover.png)
*Game Over screen*

![You Win](Screenshots/image_win.png)
*Victory screen after completing all 3 levels*

## C# Features demonstrated

| Feature | Location |
|---|---|
| LINQ | `HighScoreRepository.GetHighScore/GetTopScores`, `GameState.RemainingCoins`, `Enemy.ChooseMove` |
| Generics | `List<Coin>`, `List<Enemy>`, `IReadOnlyList<HighScoreEntry>` |
| Interfaces | `IEntity` |
| Inheritance | `Entity` → `Collectible` → `Coin` / `Key` |
| async/await | `HighScoreRepository.LoadAsync`, `SaveAsync` |
| Pattern matching | `GameEngine.HandleKeyDown` switch expression |
| IDisposable | `HighScoreRepository`, `GameRenderer`, `TextureManager` |
| Custom exceptions | `GameException`, `GameInitializationException`, `InvalidMapException` |

## AI Usage summary

See [AI_USAGE.md](AI_USAGE.md) for full details.  
GitHub Copilot (Claude Sonnet 4.6) generated: `AudioManager.cs` (entire file), the 5×7 pixel font in `SdlRenderer.cs`, `DrawPhaseMessage`, the 3 map layouts in `GameMap.cs`, and the enemy AI algorithm in `Enemy.cs`. These blocks are marked in code with `// AI-generated` / `// end AI-generated`. Everything else (game logic, entities, GameEngine, GameState, Persistence, Exceptions) was written by the author.

## Credits

| Asset | Source | License |
|---|---|---|
| Sprites & tiles | [Kenney – New Platformer Pack](https://kenney.nl/assets/new-platformer-pack) | CC0 1.0 (Public Domain) |
| Background music | [Pixabay – Gaming Music](https://pixabay.com/music/search/gaming/) | Pixabay License (free for use) |
