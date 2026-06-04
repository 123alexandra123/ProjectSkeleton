// punct de intrare al jocului: initializare sdl, bucla principala, randare
using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure;
using TheAdventure.Audio;
using TheAdventure.Exceptions;
using TheAdventure.Game;
using TheAdventure.Persistence;
using TheAdventure.Rendering;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
            throw new GameInitializationException("SDL_Init failed.");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Dungeon Escape",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                1280, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

            if (window == IntPtr.Zero)
                throw new GameInitializationException(sdl.GetErrorAsException()?.Message ?? "Window creation failed.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);

            if (renderer == IntPtr.Zero)
                throw new GameInitializationException(sdl.GetErrorAsException()?.Message ?? "Renderer creation failed.");
        }

        var dataDir    = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TheAdventure");
        Directory.CreateDirectory(dataDir);
        var scoresPath = Path.Combine(dataDir, "highscores.json");

        using var scores = HighScoreRepository.LoadAsync(scoresPath).GetAwaiter().GetResult();

        var assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets");

        using var audio = new AudioManager(assetsDir);
        var engine = new GameEngine(scores, audio);
        using var gameRenderer = new GameRenderer(sdl, window, renderer, assetsDir);

        var ev    = new Event();
        var timer = Stopwatch.StartNew();
        var quit  = false;
        var frameLimiter = Stopwatch.StartNew();

        while (!quit)
        {
            var frameMs = frameLimiter.ElapsedMilliseconds;
            if (frameMs < 16) System.Threading.Thread.Sleep((int)(16 - frameMs));
            frameLimiter.Restart();

            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit) { quit = true; break; }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    var key = (KeyCode)ev.Key.Keysym.Scancode;
                    if (key == KeyCode.Escape) { quit = true; break; }
                    engine.HandleKeyDown(key);
                }
            }

            if (quit) break;

            var elapsed = timer.Elapsed;
            timer.Restart();
            engine.Update(elapsed);

            var state = engine.State;
            gameRenderer.Clear(state.Level);

            gameRenderer.DrawMap(state.Map);

            var door = state.Door;
            gameRenderer.DrawEntitySprite(door.SpriteName, door.Col, door.Row, padding: 0,
                fallbackR: 150, fallbackG: 100, fallbackB: 50);

            foreach (var coin in state.RemainingCoins)
                gameRenderer.DrawEntitySprite(coin.SpriteName, coin.Col, coin.Row, padding: 8,
                    fallbackR: 220, fallbackG: 200, fallbackB: 50);

            if (!state.Key.IsCollected)
                gameRenderer.DrawEntitySprite(state.Key.SpriteName, state.Key.Col, state.Key.Row, padding: 8,
                    fallbackR: 220, fallbackG: 220, fallbackB: 50);

            foreach (var enemy in state.Enemies)
                gameRenderer.DrawEntitySprite(enemy.SpriteName, enemy.Col, enemy.Row, padding: 4,
                    fallbackR: 200, fallbackG: 50, fallbackB: 50);

            var player = state.Player;
            bool showPlayer = !player.IsInvincible || (DateTime.UtcNow.Millisecond / 150) % 2 == 0;
            if (showPlayer)
                gameRenderer.DrawEntitySprite(player.SpriteName, player.Col, player.Row, padding: 4,
                    fallbackR: 100, fallbackG: 200, fallbackB: 100);

            switch (state.Phase)
            {
                case GamePhase.Menu:          gameRenderer.DrawOverlay(0,   0,  20, 120); break;
                case GamePhase.LevelComplete: gameRenderer.DrawOverlay(0,   20, 10,  90); break;
                case GamePhase.GameOver:      gameRenderer.DrawOverlay(20,  0,   0, 100); break;
                case GamePhase.Victory:       gameRenderer.DrawOverlay(0,   20,  0, 100); break;
            }
            gameRenderer.DrawPhaseMessage(state.Phase, state.Level);

            gameRenderer.DrawHud(state.Score, scores.GetHighScore(),
                player.Lives, player.HasKey, state.Phase, state.Level);

            gameRenderer.Present();
        }

        scores.SaveAsync().GetAwaiter().GetResult();

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }
}
