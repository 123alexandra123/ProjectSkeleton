// clasa jucatorului: vieti, cheie, invincibilitate temporara si miscare pe grila
namespace TheAdventure.Entities;

public sealed class Player : Entity
{
    public int  Lives          { get; private set; }
    public bool HasKey         { get; private set; }
    public int  CoinsCollected { get; private set; }
    public bool IsInvincible   => _invincibleTimer > TimeSpan.Zero;

    private TimeSpan _invincibleTimer;
    private static readonly TimeSpan InvincibilityDuration = TimeSpan.FromSeconds(1.5);

    public override string SpriteName => "character_beige_idle";

    public Player(int col, int row, int lives = 3) : base(col, row)
        => Lives = lives;

    public void MoveTo(int col, int row)
    {
        Col = col;
        Row = row;
    }

    public void PickUpKey()    => HasKey = true;
    public void CollectCoin()  => CoinsCollected++;

    public void TakeHit()
    {
        if (IsInvincible) return;
        Lives--;
        _invincibleTimer = InvincibilityDuration;
    }

    public void Update(TimeSpan elapsed)
    {
        if (_invincibleTimer > TimeSpan.Zero)
            _invincibleTimer -= elapsed;
    }

    public bool IsAlive => Lives > 0;
}
