// interfata de baza pentru orice entitate de pe grila jocului
namespace TheAdventure.Entities;

public interface IEntity
{
    int Col { get; }
    int Row { get; }
    string SpriteName { get; }
}
