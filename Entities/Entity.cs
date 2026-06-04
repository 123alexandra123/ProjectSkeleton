// clasa abstracta pentru entitatile de pe grila, retine pozitia col/row
namespace TheAdventure.Entities;

public abstract class Entity : IEntity
{
    public int Col { get; protected set; }
    public int Row { get; protected set; }
    public abstract string SpriteName { get; }

    protected Entity(int col, int row)
    {
        Col = col;
        Row = row;
    }
}
