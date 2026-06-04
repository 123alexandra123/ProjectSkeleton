// cheie colectabila care deblocheaza usa de iesire
namespace TheAdventure.Entities;

public sealed class Key : Collectible
{
    public override string SpriteName => "key_yellow";
    public override int PointValue    => 50;

    public Key(int col, int row) : base(col, row) { }
}
