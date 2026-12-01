namespace PlatformerGame;

public struct Vector2
{
    public float X;
    public float Y;

    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }

    public Vector2 Add(Vector2 v) => new Vector2(X + v.X, Y + v.Y);
}

public readonly struct RectF
{
    public readonly float X;
    public readonly float Y;
    public readonly float Width;
    public readonly float Height;

    public RectF(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;

    public bool Intersects(RectF other)
    {
        return Left < other.Right &&
               Right > other.Left &&
               Top < other.Bottom &&
               Bottom > other.Top;
    }
}

public enum GameState
{
    PLAYING,
    CLEAR,
    GAMEOVER
}
