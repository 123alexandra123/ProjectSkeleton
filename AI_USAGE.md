# AI Usage Disclosure

## Tools used

- **GitHub Copilot** (model: Claude Sonnet 4.6) — agentic coding mode inside VS Code

## How each tool was used

GitHub Copilot was used in agentic mode to scaffold the rendering and audio systems, configure the project file, and suggest specific algorithms. All game design decisions, entity logic, map layouts, persistence and exception code were written by the author.

---

## What the author wrote

| File / Area | Details |
|---|---|
| `Map/GameMap.cs` — constructor, parser, `IsWalkable`, `GetTile` | Logica de parsare si validare harta — author |
| Game logic | Rules for lives, score, coin/key/door mechanic — author's design |
| `Entities/Player.cs` | Miscare, vieti, invincibilitate temporara |
| `Entities/Enemy.cs` — `Update`, `ApplyMove` | Timer-ul de miscare si aplicarea pozitiei |
| `Entities/Coin.cs`, `Key.cs`, `Door.cs`, `Collectible.cs`, `Entity.cs`, `IEntity.cs` | Ierarhia de entitati |
| `Game/GameEngine.cs` | Input handling, movement, collision detection — author |
| `Game/GameState.cs` | Mutable game state management — author |
| `Persistence/ScoreRepository.cs` | Async JSON persistence with LINQ — author |
| `Exceptions/GameException.cs` | Custom exception hierarchy — author |
| Asset selection | Sprites chosen from the Kenney platformer pack by the author |

---

## What GitHub Copilot generated or substantially contributed to

| File / Area | Marker in cod | Details |
|---|---|---|
| `Audio/AudioManager.cs` | `// AI-generated` (intregul fisier) | NAudio: incarcare OGG, mixer SFX, loop MP3 via `LoopStream` |
| `Rendering/SdlRenderer.cs` — `PixelFont` | `// AI-generated` (blocul pixel font) | Dictionarul bitmap 5×7 pentru toate caracterele |
| `Rendering/SdlRenderer.cs` — `DrawPhaseMessage` | `// AI-generated` (metoda DrawPhaseMessage) | Panoul centrat cu mesaje de faza (Menu, GameOver, Victory etc.) |
| `Map/GameMap.cs` — `Layout1`, `Layout2`, `Layout3` | `// AI-generated` (cele 3 layout-uri) | Cele 3 layout-uri de harta hard-codate |
| `Entities/Enemy.cs` — `ChooseMove`, `GetChaseMoves`, `GetRandomMoves` | `// AI-generated` (algoritmul AI) | Algoritmul AI: urmarire Manhattan distance + patrulare aleatorie |
| `TheAdventure.csproj` | — | Versiuni pachete NuGet, configurare copiere assets |
| `README.md` | — | Structura, tabel controale, tabel features C# |
| `AI_USAGE.md` | — | Template generat de Copilot, continut verificat de author |

---

## Inline markers

Blocurile generate de AI sunt marcate direct in codul sursa cu:
```csharp
// AI-generated
...
// end AI-generated
```
