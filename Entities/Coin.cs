// moneda colectabila care adauga 10 puncte la scor
namespace TheAdventure.Entities;

public sealed class Coin : Collectible
{
    public override string SpriteName => "coin_gold";
    public override int PointValue    => 10;

    public Coin(int col, int row) : base(col, row) { }
}
