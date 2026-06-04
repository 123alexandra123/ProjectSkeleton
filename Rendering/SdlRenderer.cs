// renderer sdl2: gestioneaza texturi, deseneaza harta, hud si mesaje de faza

using Silk.NET.Maths;
using Silk.NET.SDL;
using StbImageSharp;
using TheAdventure.Game;

namespace TheAdventure.Rendering;

public sealed class TextureManager : IDisposable
{
    private readonly Sdl  _sdl;
    private readonly nint _renderer;
    private readonly Dictionary<string, nint> _cache = new();
    private bool _disposed;

    public TextureManager(Sdl sdl, nint renderer) { _sdl = sdl; _renderer = renderer; }

    public bool TryLoad(string key, string filePath)
    {
        if (_cache.ContainsKey(key)) return true;
        if (!File.Exists(filePath))  return false;
        try
        {
            using var stream = File.OpenRead(filePath);
            var img = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
            unsafe
            {
                fixed (byte* pixels = img.Data)
                {
                    var surf = _sdl.CreateRGBSurfaceFrom(pixels, img.Width, img.Height, 32,
                        img.Width * 4, 0x000000FF, 0x0000FF00, 0x00FF0000, 0xFF000000);
                    if ((nint)surf == nint.Zero) return false;
                    var tex = _sdl.CreateTextureFromSurface((Renderer*)_renderer, surf);
                    _sdl.FreeSurface(surf);
                    if ((nint)tex == nint.Zero) return false;
                    _cache[key] = (nint)tex;
                    return true;
                }
            }
        }
        catch { return false; }
    }

    public nint? Get(string key) => _cache.TryGetValue(key, out var t) ? t : null;

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        unsafe { foreach (var t in _cache.Values) _sdl.DestroyTexture((Texture*)t); }
        _cache.Clear();
    }
}

public sealed class GameRenderer : IDisposable
{
    private readonly Sdl            _sdl;
    private readonly nint           _window;
    private readonly nint           _renderer;
    private readonly TextureManager _textures;
    private bool _disposed;

    // AI-generated
    private static readonly Dictionary<char, byte[]> PixelFont = new()
    {
        [' '] = [0b00000,0b00000,0b00000,0b00000,0b00000,0b00000,0b00000],
        [':'] = [0b00000,0b01100,0b01100,0b00000,0b01100,0b01100,0b00000],
        ['!'] = [0b00100,0b00100,0b00100,0b00100,0b00000,0b00000,0b00100],
        ['/'] = [0b00001,0b00010,0b00100,0b00100,0b01000,0b10000,0b10000],
        ['-'] = [0b00000,0b00000,0b00000,0b11111,0b00000,0b00000,0b00000],
        ['0'] = [0b01110,0b10001,0b10001,0b10001,0b10001,0b10001,0b01110],
        ['1'] = [0b00100,0b01100,0b00100,0b00100,0b00100,0b00100,0b01110],
        ['2'] = [0b01110,0b10001,0b00001,0b00110,0b01000,0b10000,0b11111],
        ['3'] = [0b11110,0b00001,0b00001,0b01110,0b00001,0b00001,0b11110],
        ['4'] = [0b10001,0b10001,0b10001,0b11111,0b00001,0b00001,0b00001],
        ['5'] = [0b11111,0b10000,0b10000,0b11110,0b00001,0b00001,0b11110],
        ['6'] = [0b01110,0b10000,0b10000,0b11110,0b10001,0b10001,0b01110],
        ['7'] = [0b11111,0b00001,0b00010,0b00100,0b01000,0b01000,0b01000],
        ['8'] = [0b01110,0b10001,0b10001,0b01110,0b10001,0b10001,0b01110],
        ['9'] = [0b01110,0b10001,0b10001,0b01111,0b00001,0b00001,0b01110],
        ['A'] = [0b01110,0b10001,0b10001,0b11111,0b10001,0b10001,0b10001],
        ['B'] = [0b11110,0b10001,0b10001,0b11110,0b10001,0b10001,0b11110],
        ['C'] = [0b01110,0b10001,0b10000,0b10000,0b10000,0b10001,0b01110],
        ['D'] = [0b11110,0b10001,0b10001,0b10001,0b10001,0b10001,0b11110],
        ['E'] = [0b11111,0b10000,0b10000,0b11110,0b10000,0b10000,0b11111],
        ['F'] = [0b11111,0b10000,0b10000,0b11110,0b10000,0b10000,0b10000],
        ['G'] = [0b01110,0b10001,0b10000,0b10111,0b10001,0b10001,0b01111],
        ['H'] = [0b10001,0b10001,0b10001,0b11111,0b10001,0b10001,0b10001],
        ['I'] = [0b01110,0b00100,0b00100,0b00100,0b00100,0b00100,0b01110],
        ['J'] = [0b00111,0b00010,0b00010,0b00010,0b00010,0b10010,0b01100],
        ['K'] = [0b10001,0b10010,0b10100,0b11000,0b10100,0b10010,0b10001],
        ['L'] = [0b10000,0b10000,0b10000,0b10000,0b10000,0b10000,0b11111],
        ['M'] = [0b10001,0b11011,0b10101,0b10001,0b10001,0b10001,0b10001],
        ['N'] = [0b10001,0b11001,0b10101,0b10011,0b10001,0b10001,0b10001],
        ['O'] = [0b01110,0b10001,0b10001,0b10001,0b10001,0b10001,0b01110],
        ['P'] = [0b11110,0b10001,0b10001,0b11110,0b10000,0b10000,0b10000],
        ['Q'] = [0b01110,0b10001,0b10001,0b10001,0b10101,0b10010,0b01101],
        ['R'] = [0b11110,0b10001,0b10001,0b11110,0b10100,0b10010,0b10001],
        ['S'] = [0b01110,0b10001,0b10000,0b01110,0b00001,0b10001,0b01110],
        ['T'] = [0b11111,0b00100,0b00100,0b00100,0b00100,0b00100,0b00100],
        ['U'] = [0b10001,0b10001,0b10001,0b10001,0b10001,0b10001,0b01110],
        ['V'] = [0b10001,0b10001,0b10001,0b10001,0b10001,0b01010,0b00100],
        ['W'] = [0b10001,0b10001,0b10001,0b10101,0b10101,0b11011,0b10001],
        ['X'] = [0b10001,0b10001,0b01010,0b00100,0b01010,0b10001,0b10001],
        ['Y'] = [0b10001,0b10001,0b01010,0b00100,0b00100,0b00100,0b00100],
        ['Z'] = [0b11111,0b00001,0b00010,0b00100,0b01000,0b10000,0b11111],
    };
    // end AI-generated

    public int TileSize { get; private set; } = 48;
    public int OffsetX  { get; private set; } = 0;
    public int OffsetY  { get; private set; } = 60;
    public int WinW     { get; private set; } = 1280;
    public int WinH     { get; private set; } = 800;

    public GameRenderer(Sdl sdl, nint window, nint renderer, string assetsDir)
    {
        _sdl = sdl; _window = window; _renderer = renderer;
        _textures = new TextureManager(sdl, renderer);
        LoadAssets(assetsDir);
        RefreshLayout();
    }

    private void RefreshLayout()
    {
        unsafe
        {
            int w, h;
            _sdl.GetWindowSize((Window*)_window, &w, &h);
            WinW = w; WinH = h;
        }
        // Fit 16 cols and 14 rows inside the window minus HUD bar
        int availW = WinW;
        int availH = WinH - 60;
        TileSize = Math.Max(8, Math.Min(availW / 16, availH / 14));
        OffsetX  = (WinW - 16 * TileSize) / 2;
        OffsetY  = 60;
    }

    private void LoadAssets(string dir)
    {
        string[] sprites =
        [
            "character_beige_idle", "character_pink_idle",
            "slime_normal_rest", "slime_normal_walk_a", "slime_fire_rest", "bee_rest",
            "coin_gold", "key_yellow",
            "door_closed", "door_closed_top", "door_open", "door_open_top",
            "terrain_grass_block_top", "terrain_grass_block_top_left",
            "terrain_grass_block_top_right", "terrain_grass_block_center",
            "terrain_grass_block_left", "terrain_grass_block_right",
            "terrain_grass_block_bottom", "terrain_grass_block_bottom_left",
            "terrain_grass_block_bottom_right", "terrain_dirt_block_center",
            "bush", "grass", "rock",
            "brick_brown", "brick_grey",
            "hud_heart", "hud_heart_empty", "hud_key_yellow",
        ];
        foreach (var s in sprites) _textures.TryLoad(s, Path.Combine(dir, s + ".png"));
    }

    public void Clear(int level = 1)
    {
        RefreshLayout();
        var (r, g, b) = level switch
        {
            2 => ((byte)20, (byte)10, (byte)5),    // dark underground
            3 => ((byte)15, (byte)15, (byte)50),   // dark castle night
            _ => ((byte)92, (byte)148, (byte)252), // bright sky
        };
        unsafe
        {
            _sdl.SetRenderDrawColor((Renderer*)_renderer, r, g, b, 255);
            _sdl.RenderClear((Renderer*)_renderer);
        }
    }

    public void Present() { unsafe { _sdl.RenderPresent((Renderer*)_renderer); } }

    public void DrawMap(Map.GameMap map)
    {
        var (wallTop, wallCenter, floorTile) = map.Level switch
        {
            2 => ("brick_brown", "brick_brown", "terrain_dirt_block_center"),
            3 => ("brick_grey",  "brick_grey",  "terrain_dirt_block_center"),
            _ => ("terrain_grass_block_top", "terrain_grass_block_center", "terrain_dirt_block_center"),
        };

        for (int r = 0; r < map.Rows; r++)
        {
            for (int c = 0; c < map.Cols; c++)
            {
                var tile = map.GetTile(c, r);
                if (tile == Map.TileType.Wall)
                {
                    string sprite;
                    if (map.Level == 1)
                    {
                        bool topFloor   = r == 0            || map.GetTile(c, r-1) == Map.TileType.Floor;
                        bool leftFloor  = c == 0            || map.GetTile(c-1, r) == Map.TileType.Floor;
                        bool rightFloor = c == map.Cols - 1 || map.GetTile(c+1, r) == Map.TileType.Floor;
                        sprite = (topFloor, leftFloor, rightFloor) switch
                        {
                            (true, true,  false) => "terrain_grass_block_top_left",
                            (true, false, true)  => "terrain_grass_block_top_right",
                            (true, false, false) => "terrain_grass_block_top",
                            (false, true, false) => "terrain_grass_block_left",
                            (false, false, true) => "terrain_grass_block_right",
                            _                    => wallCenter,
                        };
                    }
                    else
                    {
                        bool topFloor = r == 0 || map.GetTile(c, r-1) == Map.TileType.Floor;
                        sprite = topFloor ? wallTop : wallCenter;
                    }
                    DrawTile(sprite, c, r, 80, 80, 80);
                }
                else
                {
                    DrawTile(floorTile, c, r, 139, 115, 85);
                }
            }
        }
    }

    public void DrawTile(string key, int col, int row, byte fbR, byte fbG, byte fbB)
    {
        int x = OffsetX + col * TileSize;
        int y = OffsetY + row * TileSize;
        if (_textures.Get(key) is { } tex) RenderTexture(tex, x, y, TileSize, TileSize);
        else DrawRect(x, y, TileSize, TileSize, fbR, fbG, fbB);
    }

    public void DrawEntitySprite(string key, int col, int row, int padding,
        byte fallbackR = 200, byte fallbackG = 200, byte fallbackB = 200)
    {
        int x = OffsetX + col * TileSize + padding;
        int y = OffsetY + row * TileSize + padding;
        int s = TileSize - padding * 2;
        if (_textures.Get(key) is { } tex) RenderTexture(tex, x, y, s, s);
        else DrawRect(x, y, s, s, fallbackR, fallbackG, fallbackB);
    }

    private void RenderTexture(nint texture, int x, int y, int w, int h)
    {
        unsafe
        {
            int tw, th;
            _sdl.QueryTexture((Texture*)texture, null, null, &tw, &th);
            var src = new Rectangle<int>(Vector2D<int>.Zero, new Vector2D<int>(tw, th));
            var dst = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(w, h));
            _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texture, ref src, ref dst);
        }
    }

    public void DrawRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        unsafe
        {
            var rnd  = (Renderer*)_renderer;
            _sdl.SetRenderDrawColor(rnd, r, g, b, a);
            var rect = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(w, h));
            _sdl.RenderFillRect(rnd, ref rect);
        }
    }

    public void DrawOverlay(byte r, byte g, byte b, byte a)
    {
        unsafe
        {
            var rnd  = (Renderer*)_renderer;
            _sdl.SetRenderDrawBlendMode(rnd, BlendMode.Blend);
            _sdl.SetRenderDrawColor(rnd, r, g, b, a);
            var rect = new Rectangle<int>(new Vector2D<int>(0, 0), new Vector2D<int>(WinW, WinH));
            _sdl.RenderFillRect(rnd, ref rect);
            _sdl.SetRenderDrawBlendMode(rnd, BlendMode.None);
        }
    }

    private static int MeasureText(string text, int ps)
        => text.Sum(c => (c == ' ' ? 3 : 6) * ps);

    private void DrawChar(char c, int x, int y, int ps, byte r, byte g, byte b)
    {
        if (!PixelFont.TryGetValue(char.ToUpper(c), out var glyph)) return;
        for (int row = 0; row < 7; row++)
            for (int col = 0; col < 5; col++)
                if (((glyph[row] >> (4 - col)) & 1) == 1)
                    DrawRect(x + col * ps, y + row * ps, ps, ps, r, g, b);
    }

    private void DrawText(string text, int x, int y, int ps, byte r, byte g, byte b)
    {
        int cx = x;
        foreach (var c in text)
        {
            DrawChar(c, cx, y, ps, r, g, b);
            cx += (c == ' ' ? 3 : 6) * ps;
        }
    }

    public void DrawHud(int score, int highScore, int lives, bool hasKey, GamePhase phase, int level)
    {
        const int Ps  = 4;
        const int Hsz = 44; // heart sprite size in HUD
        DrawRect(0, 0, WinW, 58, 20, 20, 40);
        int ty = (58 - Hsz) / 2;
        int cx = 8;

        for (int i = 0; i < 3; i++)
        {
            string heartKey = i < lives ? "hud_heart" : "hud_heart_empty";
            if (_textures.Get(heartKey) is { } htex)
                RenderTexture(htex, cx, ty, Hsz, Hsz);
            else
            {
                byte hr = (byte)(i < lives ? 220 : 60);
                DrawRect(cx, ty, Hsz, Hsz, hr, 40, 40);
            }
            cx += Hsz + 4;
        }
        cx += 8;

        int ttyKey = (58 - 7 * Ps) / 2;
        DrawText("KEY:", cx, ttyKey, Ps, 180, 180, 180);
        cx += MeasureText("KEY:", Ps) + Ps;

        if (!hasKey)
            DrawRect(cx, ty, Hsz, Hsz, 40, 40, 40);
        else if (_textures.Get("hud_key_yellow") is { } ktex)
            RenderTexture(ktex, cx, ty, Hsz, Hsz);
        else
            DrawRect(cx, ty, Hsz, Hsz, 220, 200, 50);
        cx += Hsz + 16;

        int tty = (58 - 7 * Ps) / 2;

        string scoreStr = $"SCORE:{score}";
        DrawText(scoreStr, cx, tty, Ps, 255, 220, 50);
        cx += MeasureText(scoreStr, Ps) + Ps * 4;

        string bestStr = $"BEST:{highScore}";
        DrawText(bestStr, cx, tty, Ps, 150, 220, 150);
        cx += MeasureText(bestStr, Ps) + Ps * 4;

        DrawText($"LEVEL:{level}/3", cx, tty, Ps, 150, 200, 255);

        UpdateTitle(score, highScore, level);
    }

    // AI-generated
    public void DrawPhaseMessage(GamePhase phase, int level)
    {
        if (phase == GamePhase.Playing) return;

        const int Ps = 8;
        string[] lines = phase switch
        {
            GamePhase.Menu          => new[] { "DUNGEON ESCAPE", "", "ENTER - START", "ESC - CLOSE" },
            GamePhase.LevelComplete => new[] { $"LEVEL {level} DONE!", "", "ENTER - CONTINUE" },
            GamePhase.GameOver      => new[] { "GAME OVER", "", "ENTER - RETRY", "ESC - CLOSE" },
            GamePhase.Victory       => new[] { "YOU WIN!", "ALL LEVELS DONE!", "", "ENTER - RESTART", "ESC - CLOSE" },
            _                       => Array.Empty<string>(),
        };
        (byte tr, byte tg, byte tb) = phase switch
        {
            GamePhase.Menu          => ((byte)180, (byte)220, (byte)255),
            GamePhase.LevelComplete => ((byte)80,  (byte)255, (byte)120),
            GamePhase.GameOver      => ((byte)255, (byte)80,  (byte)80),
            GamePhase.Victory       => ((byte)255, (byte)220, (byte)50),
            _                       => ((byte)255, (byte)255, (byte)255),
        };
        (byte pr, byte pg, byte pb) = phase switch
        {
            GamePhase.Menu          => ((byte)10,  (byte)20,  (byte)60),
            GamePhase.LevelComplete => ((byte)10,  (byte)50,  (byte)20),
            GamePhase.GameOver      => ((byte)60,  (byte)10,  (byte)10),
            GamePhase.Victory       => ((byte)50,  (byte)40,  (byte)10),
            _                       => ((byte)20,  (byte)20,  (byte)20),
        };

        const int PadX = 40, PadY = 20, LineGap = 4;
        int lineH  = 7 * Ps + LineGap;
        int totalH = lines.Length * lineH - LineGap;
        int panelW = lines.Max(l => MeasureText(l, Ps)) + PadX * 2;
        int panelH = totalH + PadY * 2;
        int panelX = (WinW - panelW) / 2;
        int panelY = (WinH - panelH) / 2;

        DrawRect(panelX + 6, panelY + 6, panelW, panelH, 0, 0, 0, 160);
        DrawRect(panelX, panelY, panelW, panelH, pr, pg, pb, 230);
        DrawRect(panelX,          panelY,          panelW, 2,      tr, tg, tb);
        DrawRect(panelX,          panelY+panelH-2, panelW, 2,      tr, tg, tb);
        DrawRect(panelX,          panelY,          2,      panelH, tr, tg, tb);
        DrawRect(panelX+panelW-2, panelY,          2,      panelH, tr, tg, tb);

        int startY = panelY + PadY;
        for (int i = 0; i < lines.Length; i++)
        {
            int w = MeasureText(lines[i], Ps);
            int x = (WinW - w) / 2;
            int y = startY + i * lineH;
            DrawText(lines[i], x + 2, y + 2, Ps, 0, 0, 0);
            DrawText(lines[i], x, y, Ps, tr, tg, tb);
        }
    }

    // end AI-generated

    private void UpdateTitle(int score, int hs, int level)
    {
        var title = $"Dungeon Escape | Lv {level}/3 | Score: {score} | Best: {hs}";
        unsafe
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(title + '\0');
            fixed (byte* ptr = bytes) _sdl.SetWindowTitle((Window*)_window, ptr);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _textures.Dispose();
    }
}

