// motorul de joc: procesare input, actualizare entitati si verificare coliziuni
using TheAdventure.Audio;
using TheAdventure.Persistence;

namespace TheAdventure.Game;

public sealed class GameEngine
{
    private readonly GameState          _state;
    private readonly HighScoreRepository _scores;
    private readonly AudioManager?       _audio;

    public GameState State => _state;

    public GameEngine(HighScoreRepository scores, AudioManager? audio = null)
    {
        _scores = scores;
        _audio  = audio;
        _state  = new GameState();
    }

    public void HandleKeyDown(KeyCode key)
    {
        switch (_state.Phase)
        {
            case GamePhase.Menu or GamePhase.GameOver or GamePhase.Victory:
                if (key is KeyCode.Return or KeyCode.Space)
                    _state.StartGame();
                break;

            case GamePhase.LevelComplete:
                if (key is KeyCode.Return or KeyCode.Space)
                    _state.AdvanceLevel();
                break;

            case GamePhase.Playing:
                var (dc, dr) = key switch
                {
                    KeyCode.Up    or KeyCode.W => ( 0, -1),
                    KeyCode.Down  or KeyCode.S => ( 0,  1),
                    KeyCode.Left  or KeyCode.A => (-1,  0),
                    KeyCode.Right or KeyCode.D => ( 1,  0),
                    _                          => ( 0,  0),
                };
                if (dc != 0 || dr != 0)
                    TryMovePlayer(dc, dr);
                break;
        }
    }

    public void Update(TimeSpan elapsed)
    {
        if (_state.Phase != GamePhase.Playing) return;

        _state.Player.Update(elapsed);

        foreach (var enemy in _state.Enemies)
        {
            var move = enemy.Update(elapsed, _state.Player, _state.Map);
            if (move is { } m)
            {
                enemy.ApplyMove(m.Col, m.Row);
                CheckEnemyCollision(enemy);
            }
        }
    }

    private void TryMovePlayer(int dc, int dr)
    {
        int nc = _state.Player.Col + dc;
        int nr = _state.Player.Row + dr;

        if (!_state.Map.IsWalkable(nc, nr))
            return;

        var door = _state.Door;
        if (nc == door.Col && nr == door.Row)
        {
            if (_state.Player.HasKey)
            {
                door.Open();
                _state.AddScore(100);

                if (_state.IsLastLevel)
                {
                    _scores.AddScore(_state.Score);
                    _state.SetPhase(GamePhase.Victory);
                    _audio?.Play(SoundEffect.Victory);
                }
                else
                {
                    _state.SetPhase(GamePhase.LevelComplete);
                    _audio?.Play(SoundEffect.LevelComplete);
                }
                return;
            }
            _audio?.Play(SoundEffect.Bump);
            return;
        }

        _state.Player.MoveTo(nc, nr);

        var key = _state.Key;
        if (!key.IsCollected && nc == key.Col && nr == key.Row)
        {
            key.Collect();
            _state.Player.PickUpKey();
            _state.AddScore(key.PointValue);
            _audio?.Play(SoundEffect.Key);
        }

        var coin = _state.Coins.FirstOrDefault(c => !c.IsCollected && c.Col == nc && c.Row == nr);
        if (coin != null)
        {
            coin.Collect();
            _state.Player.CollectCoin();
            _state.AddScore(coin.PointValue);
            _audio?.Play(SoundEffect.Coin);
        }

        foreach (var enemy in _state.Enemies)
            CheckEnemyCollision(enemy);
    }

    private void CheckEnemyCollision(Entities.Enemy enemy)
    {
        var p = _state.Player;
        if (p.IsInvincible) return;
        if (enemy.Col != p.Col || enemy.Row != p.Row) return;

        p.TakeHit();
        _audio?.Play(SoundEffect.Hurt);
        if (!p.IsAlive)
        {
            _scores.AddScore(_state.Score);
            _state.SetPhase(GamePhase.GameOver);
            _audio?.Play(SoundEffect.GameOver);
        }
    }
}
