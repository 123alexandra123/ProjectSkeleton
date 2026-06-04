// harta jocului: parseaza layout-ul hard-codat si extrage pozitiile entitatilor
using TheAdventure.Entities;
using TheAdventure.Exceptions;

namespace TheAdventure.Map;

public sealed class GameMap
{
    // AI-generated
    private static readonly string[] Layout1 =
    [
        "################",
        "#P.....#.......#",
        "#.##.##.####.#.#",
        "#..#.C..C..#.#.#",
        "##.#.#####.#.#.#",
        "#..#.......#...#",
        "#.###.####.###.#",
        "#.....C..E.K...#",
        "#.#####.#####.##",
        "#.E.....C...E..#",
        "##.###.###.###.#",
        "#....E.....C...#",
        "#.##########.#.#",
        "#...........C.D#",
    ];

    private static readonly string[] Layout2 =
    [
        "################",
        "#P.E.........C.#",
        "#.####.#####.#.#",
        "#.#..C.....C.#.#",
        "#.#.####.###.#.#",
        "#...#..E.....#.#",
        "#.###.###.##.#.#",
        "#.E...K.....E..#",
        "#.#####.#.####.#",
        "#E....C.....E.C#",
        "##.###.###.###.#",
        "#....E...E.C...#",
        "#.##########.#.#",
        "#..E.......C..D#",
    ];

    private static readonly string[] Layout3 =
    [
        "################",
        "#P.............#",
        "#.##.####.##.###",
        "#..C.......C...#",
        "###.#.##.#.#.###",
        "#...E.....E....#",
        "#.##.####.##.#.#",
        "#....K.....E...#",
        "#.##.####.##.#.#",
        "#...E.....E..C.#",
        "###.#.##.#.#.###",
        "#..C.......C...#",
        "#.##.####.##.#.#",
        "#E.........C..D#",
    ];
    // end AI-generated

    private static string[] GetLayout(int level) => level switch
    {
        2 => Layout2,
        3 => Layout3,
        _ => Layout1,
    };

    public int Level { get; }
    public int Cols  { get; }
    public int Rows  { get; }

    private readonly TileType[,] _tiles;

    public (int Col, int Row) PlayerSpawn   { get; private set; }
    public (int Col, int Row) DoorPosition  { get; private set; }
    public (int Col, int Row) KeyPosition   { get; private set; }
    public IReadOnlyList<(int Col, int Row)> CoinPositions  { get; private set; }
    public IReadOnlyList<(int Col, int Row)> EnemyPositions { get; private set; }

    public GameMap(int level = 1)
    {
        Level = level;
        var layout = GetLayout(level);
        Cols = layout[0].Length;
        Rows = layout.Length;

        if (layout.Any(row => row.Length != Cols))
            throw new InvalidMapException($"Level {level}: all map rows must have the same length.");

        _tiles = new TileType[Rows, Cols];

        var coins   = new List<(int, int)>();
        var enemies = new List<(int, int)>();
        bool hasPlayer = false, hasDoor = false, hasKey = false;

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                char ch = layout[r][c];
                _tiles[r, c] = ch == '#' ? TileType.Wall : TileType.Floor;

                switch (ch)
                {
                    case 'P': PlayerSpawn  = (c, r); hasPlayer = true; break;
                    case 'D': DoorPosition = (c, r); hasDoor   = true; break;
                    case 'K': KeyPosition  = (c, r); hasKey    = true; break;
                    case 'C': coins.Add((c, r));                       break;
                    case 'E': enemies.Add((c, r));                     break;
                }
            }
        }

        if (!hasPlayer) throw new InvalidMapException($"Level {level}: map has no player spawn (P).");
        if (!hasDoor)   throw new InvalidMapException($"Level {level}: map has no door (D).");
        if (!hasKey)    throw new InvalidMapException($"Level {level}: map has no key (K).");

        CoinPositions  = coins.AsReadOnly();
        EnemyPositions = enemies.AsReadOnly();
    }

    public TileType GetTile(int col, int row) => _tiles[row, col];

    public bool IsWalkable(int col, int row)
        => col >= 0 && col < Cols && row >= 0 && row < Rows
        && _tiles[row, col] == TileType.Floor;
}
