using ConsoleEngine;

namespace PlatformerGame;

public class Camera
{
    public float X { get; private set; }
    public int ViewWidth { get; }

    public Camera(int viewWidth)
    {
        ViewWidth = viewWidth;
    }

    public void Follow(GameObject target, float mapWidth)
    {
        float desiredX = target.Pos.X - (ViewWidth / 2f);
        float maxCamX = MathF.Max(0f, mapWidth - ViewWidth);
        X = Math.Clamp(desiredX, 0f, maxCamX);
    }
}

public class InputManager
{
    private float _moveHoldTimer;
    private int _lastMoveDir;
    private const float MoveHoldGrace = 0.14f;

    public int HorizontalAxis { get; private set; }
    public bool JumpPressed { get; private set; }

    public void Update(InputState keyboard, float deltaTime)
    {
        JumpPressed = keyboard.WasPressed(ConsoleKey.Spacebar) ||
                      keyboard.WasPressed(ConsoleKey.UpArrow) ||
                      keyboard.WasPressed(ConsoleKey.W);

        int dir = 0;
        if (keyboard.WasPressed(ConsoleKey.LeftArrow) || keyboard.WasPressed(ConsoleKey.A))
            dir -= 1;
        if (keyboard.WasPressed(ConsoleKey.RightArrow) || keyboard.WasPressed(ConsoleKey.D))
            dir += 1;

        if (dir != 0)
        {
            _lastMoveDir = dir;
            _moveHoldTimer = MoveHoldGrace;
        }
        else if (_moveHoldTimer > 0f)
        {
            _moveHoldTimer -= deltaTime;
            if (_moveHoldTimer <= 0f)
                _lastMoveDir = 0;
        }

        HorizontalAxis = _lastMoveDir;
    }
}
