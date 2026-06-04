// starea mutabila a jocului: harta, entitati, scor, nivel, faza curenta
using TheAdventure.Entities;
using TheAdventure.Map;

namespace TheAdventure.Game;

public sealed class GameState
{
    public GameMap     Map     { get; private set; }
    public Player      Player  { get; private set; }
    public Door        Door    { get; private set; }
    public Key         Key     { get; private set; }
    public List<Coin>  Coins   { get; private set; }
    public List<Enemy> Enemies { get; private set; }

    public int       Score { get; private set; }
    public int       Level { get; private set; }
    public GamePhase Phase { get; private set; }

    public bool IsLastLevel => Level >= 3;

    public GameState()
    {
        Level   = 1;
        Map     = new GameMap(Level);
        Phase   = GamePhase.Menu;
        Player  = CreatePlayer();
        Door    = new Door(Map.DoorPosition.Col, Map.DoorPosition.Row);
        Key     = new Key(Map.KeyPosition.Col,   Map.KeyPosition.Row);
        Coins   = Map.CoinPositions.Select(p  => new Coin(p.Col, p.Row)).ToList();
        Enemies = CreateEnemies();
    }

    private Player CreatePlayer()
        => new(Map.PlayerSpawn.Col, Map.PlayerSpawn.Row, lives: 3);

    private List<Enemy> CreateEnemies()
    {
        string sprite = Level switch
        {
            2 => "slime_fire_rest",
            3 => "bee_rest",
            _ => "slime_normal_rest",
        };
        return Map.EnemyPositions.Select(p => new Enemy(p.Col, p.Row, sprite)).ToList();
    }

    public void StartGame()
    {
        Level   = 1;
        Score   = 0;
        Phase   = GamePhase.Playing;
        LoadLevel();
    }

    public void AdvanceLevel()
    {
        Level++;
        Phase = GamePhase.Playing;
        LoadLevel();
    }

    private void LoadLevel()
    {
        Map     = new GameMap(Level);
        Player  = CreatePlayer();
        Door    = new Door(Map.DoorPosition.Col, Map.DoorPosition.Row);
        Key     = new Key(Map.KeyPosition.Col,   Map.KeyPosition.Row);
        Coins   = Map.CoinPositions.Select(p  => new Coin(p.Col, p.Row)).ToList();
        Enemies = CreateEnemies();
    }

    public void AddScore(int points) => Score += points;
    public void SetPhase(GamePhase phase) => Phase = phase;

    public IEnumerable<Coin> RemainingCoins => Coins.Where(c => !c.IsCollected);
}
