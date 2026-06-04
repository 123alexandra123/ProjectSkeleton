// usa de iesire: se deschide cand jucatorul are cheia
namespace TheAdventure.Entities;

public sealed class Door : Entity
{
    public bool IsOpen { get; private set; }

    public override string SpriteName => IsOpen ? "door_open" : "door_closed";

    public Door(int col, int row) : base(col, row) { }

    public void Open() => IsOpen = true;
}
