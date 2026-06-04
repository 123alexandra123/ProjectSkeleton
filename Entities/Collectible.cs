// clasa abstracta pentru obiectele colectabile de pe harta
namespace TheAdventure.Entities;

public abstract class Collectible : Entity
{
    public bool IsCollected { get; private set; }
    public abstract int PointValue { get; }

    protected Collectible(int col, int row) : base(col, row) { }

    public virtual void Collect() => IsCollected = true;
}
