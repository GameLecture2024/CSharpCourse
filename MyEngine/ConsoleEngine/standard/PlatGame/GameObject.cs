using ConsoleEngine;

namespace PlatformerGame;

public abstract class GameObject : ICollidable
{
    public Vector2 Pos;
    public float Width { get; protected set; }
    public float Height { get; protected set; }
    public char Symbol { get; protected set; }
    public bool IsActive { get; set; } = true;

    public RectF Bounds => new RectF(Pos.X, Pos.Y, Width, Height);

    protected GameObject(float x, float y, float width, float height, char symbol)
    {
        Pos = new Vector2(x, y);
        Width = width;
        Height = height;
        Symbol = symbol;
    }

    public bool CheckAABB(ICollidable other)
    {
        return Bounds.Intersects(other.Bounds);
    }

    public virtual void Draw(Screen screen, float camX)
    {
        if (!IsActive) return;
        int startX = (int)MathF.Round(Pos.X - camX);
        int startY = (int)MathF.Round(Pos.Y);
        int w = Math.Max(1, (int)MathF.Round(Width));
        int h = Math.Max(1, (int)MathF.Round(Height));

        for (int dy = 0; dy < h; dy++)
        {
            for (int dx = 0; dx < w; dx++)
            {
                screen.Draw(startX + dx, startY + dy, Symbol);
            }
        }
    }
}

public abstract class MovableEntity : GameObject, IUpdatable
{
    public Vector2 Vel;
    public float Speed { get; protected set; }

    protected MovableEntity(float x, float y, float width, float height, char symbol, float speed)
        : base(x, y, width, height, symbol)
    {
        Speed = speed;
    }

    public abstract void Update(float deltaTime);

    protected void Move(float deltaTime)
    {
        Pos.X += Vel.X * deltaTime;
        Pos.Y += Vel.Y * deltaTime;
    }
}
