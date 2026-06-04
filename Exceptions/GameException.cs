// exceptii personalizate pentru erorile de initializare si validare a hartii
namespace TheAdventure.Exceptions;

public class GameException : Exception
{
    public GameException(string message) : base(message) { }
    public GameException(string message, Exception inner) : base(message, inner) { }
}

public sealed class GameInitializationException : GameException
{
    public GameInitializationException(string detail)
        : base($"Game initialization failed: {detail}") { }
}

public sealed class InvalidMapException : GameException
{
    public InvalidMapException(string detail)
        : base($"Invalid map: {detail}") { }
}
