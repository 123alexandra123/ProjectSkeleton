// inamic cu ai: patruleaza aleatoriu sau urmareste jucatorul la distanta mica
using TheAdventure.Map;

namespace TheAdventure.Entities;

public sealed class Enemy : Entity
{
    public override string SpriteName { get; }

    private static readonly TimeSpan MoveInterval = TimeSpan.FromMilliseconds(700);
    private TimeSpan _moveTimer;
    private static readonly Random Rng = Random.Shared;
    private const int ChaseRange = 4;

    public Enemy(int col, int row, string spriteName = "slime_normal_rest") : base(col, row)
    {
        SpriteName = spriteName;
    }

    public (int Col, int Row)? Update(TimeSpan elapsed, Player player, GameMap map)
    {
        _moveTimer += elapsed;
        if (_moveTimer < MoveInterval)
            return null;

        _moveTimer -= MoveInterval;
        return ChooseMove(player, map);
    }

    public void ApplyMove(int col, int row)
    {
        Col = col;
        Row = row;
    }

    // AI-generated
    private (int Col, int Row)? ChooseMove(Player player, GameMap map)
    {
        int manhattan = Math.Abs(Col - player.Col) + Math.Abs(Row - player.Row);

        var candidates = manhattan <= ChaseRange
            ? GetChaseMoves(player)
            : GetRandomMoves();

        var valid = candidates.Where(m => map.IsWalkable(m.Col, m.Row)).ToList();
        if (valid.Count == 0) return null;

        return valid[Rng.Next(valid.Count)];
    }

    private IEnumerable<(int Col, int Row)> GetChaseMoves(Player player)
    {
        var deltas = new (int dc, int dr)[] { (0, -1), (0, 1), (-1, 0), (1, 0) };
        return deltas
            .Select(d => (Col: Col + d.dc, Row: Row + d.dr))
            .OrderBy(m => Math.Abs(m.Col - player.Col) + Math.Abs(m.Row - player.Row));
    }

    private IEnumerable<(int Col, int Row)> GetRandomMoves()
    {
        var deltas = new (int dc, int dr)[] { (0, -1), (0, 1), (-1, 0), (1, 0) };
        return deltas
            .OrderBy(_ => Rng.Next())
            .Select(d => (Col: Col + d.dc, Row: Row + d.dr));
    }
    // end AI-generated
}
