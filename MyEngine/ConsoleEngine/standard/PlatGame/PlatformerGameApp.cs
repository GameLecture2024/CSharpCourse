using ConsoleEngine;

namespace PlatformerGame;

public class PlatformerGameApp : GameBase
{
    private const int ScreenWidth = 40;
    private const int ScreenHeight = 20;
    private const float MapWidth = 90f;

    private readonly List<GameObject> _objects = new();
    private readonly Camera _camera = new(ScreenWidth);
    private readonly InputManager _inputManager = new();

    private Player _player = null!;
    private int _score;
    private int _lives = 3;
    private GameState _state = GameState.PLAYING;

    public PlatformerGameApp() : base(ScreenWidth, ScreenHeight, 30)
    {
        ShowStats = true;
        LoadStage(1);
    }

    public void LoadStage(int index)
    {
        _objects.Clear();
        _player = new Player(2f, 14f);

        _objects.Add(new Platform(0f, 18f, 25f, 2f));
        _objects.Add(new Platform(29f, 18f, 22f, 2f));
        _objects.Add(new Platform(56f, 18f, 34f, 2f));

        _objects.Add(new Platform(10f, 14f, 6f, 1f));
        _objects.Add(new Platform(19f, 11f, 5f, 1f));
        _objects.Add(new MovingPlatform(35f, 14f, 5f, 1f, 33f, 47f, 4.5f));
        _objects.Add(new Platform(51f, 12f, 5f, 1f));
        _objects.Add(new Platform(63f, 14f, 7f, 1f));

        _objects.Add(new Trap(16f, 17f, 2f, 1f));
        _objects.Add(new Trap(44f, 17f, 3f, 1f));

        _objects.Add(new Enemy(30f, 17f, 30f, 42f, 3.5f));
        _objects.Add(new Enemy(64f, 13f, 63f, 70f, 3.0f));

        _objects.Add(new Item(12f, 12f, 100));
        _objects.Add(new Item(21f, 9f, 150));
        _objects.Add(new Item(39f, 12f, 200));
        _objects.Add(new Item(66f, 12f, 200));

        _objects.Add(new Goal(84f, 16f));

        _camera.Follow(_player, MapWidth);
    }

    public void ResetAll()
    {
        _score = 0;
        _lives = 3;
        _state = GameState.PLAYING;
        LoadStage(1);
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.PLAYING)
        {
            if (Keyboard.WasPressed(ConsoleKey.R))
                ResetAll();
            return;
        }

        _inputManager.Update(Keyboard, deltaTime);

        if (_inputManager.JumpPressed)
            _player.BufferJump();

        _player.Vel.X = _inputManager.HorizontalAxis * _player.Speed;

        foreach (var obj in _objects)
        {
            if (obj is IUpdatable updatable && updatable.IsActive)
                updatable.Update(deltaTime);
        }

        bool wasGrounded = _player.IsGrounded;
        _player.Update(deltaTime);

        _player.Pos.X = Math.Clamp(_player.Pos.X + _player.Vel.X * deltaTime, 0f, MapWidth - _player.Width);
        ResolveHorizontalCollisions();

        _player.IsGrounded = false;
        _player.Pos.Y += _player.Vel.Y * deltaTime;
        ResolveVerticalCollisions(deltaTime);

        _player.UpdateCoyoteTimer(deltaTime, wasGrounded);
        _player.TryExecuteJump();

        HandleEntityInteractions();

        if (_player.Pos.Y > ScreenHeight)
        {
            DamagePlayer();
        }

        _camera.Follow(_player, MapWidth);
    }

    private void ResolveHorizontalCollisions()
    {
        foreach (var obj in _objects)
        {
            if (obj is Platform { IsSolid: true } || obj is MovingPlatform)
            {
                if (_player.CheckAABB(obj))
                {
                    if (_player.Vel.X > 0f)
                        _player.Pos.X = obj.Bounds.Left - _player.Width;
                    else if (_player.Vel.X < 0f)
                        _player.Pos.X = obj.Bounds.Right;
                }
            }
        }
    }

    private void ResolveVerticalCollisions(float deltaTime)
    {
        foreach (var obj in _objects)
        {
            if (obj is Platform { IsSolid: true } || obj is MovingPlatform)
            {
                if (_player.CheckAABB(obj))
                {
                    if (_player.Vel.Y >= 0f)
                    {
                        _player.Pos.Y = obj.Bounds.Top - _player.Height;
                        _player.Vel.Y = 0f;
                        _player.IsGrounded = true;

                        if (obj is MovingPlatform mp)
                        {
                            mp.CarryPlayer(_player, deltaTime);
                        }
                    }
                    else if (_player.Vel.Y < 0f)
                    {
                        _player.Pos.Y = obj.Bounds.Bottom;
                        _player.Vel.Y = 0f;
                    }
                }
            }
        }
    }

    private void HandleEntityInteractions()
    {
        foreach (var obj in _objects)
        {
            if (!obj.IsActive || !_player.CheckAABB(obj)) continue;

            switch (obj)
            {
                case Item { Collected: false } item:
                    item.Collected = true;
                    item.IsActive = false;
                    _score += item.Points;
                    break;

                case Enemy { Alive: true } enemy:
                    if (_player.Vel.Y > 0f && _player.Bounds.Bottom - _player.Vel.Y * 0.05f <= enemy.Bounds.Top + 0.5f)
                    {
                        enemy.Stomp();
                        _player.Vel.Y = _player.JumpForce * 0.7f;
                        _score += 200;
                    }
                    else
                    {
                        DamagePlayer();
                        return;
                    }
                    break;

                case Trap:
                    DamagePlayer();
                    return;

                case Goal:
                    _state = GameState.CLEAR;
                    return;
            }
        }
    }

    private void DamagePlayer()
    {
        _lives--;
        if (_lives <= 0)
        {
            _state = GameState.GAMEOVER;
        }
        else
        {
            _player.Pos = new Vector2(2f, 14f);
            _player.Vel = new Vector2(0f, 0f);
            _player.IsGrounded = false;
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (var obj in _objects)
        {
            obj.Draw(screen, _camera.X);
        }

        _player.Draw(screen, _camera.X);

        screen.DrawText(0, 0, $"SCORE:{_score} LIVES:{_lives}");
        screen.DrawText(0, 1, "MOVE:A/D or <-/-> JUMP:SPACE");

        if (_state == GameState.GAMEOVER)
            screen.DrawText(10, 9, "GAME OVER - R: RETRY");
        else if (_state == GameState.CLEAR)
            screen.DrawText(11, 9, "STAGE CLEAR! - R: RETRY");
    }
}
