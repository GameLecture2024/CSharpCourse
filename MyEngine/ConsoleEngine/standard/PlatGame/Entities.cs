using ConsoleEngine;

namespace PlatformerGame;

public class Platform : GameObject
{
    public bool IsSolid { get; }

    public Platform(float x, float y, float width, float height, bool isSolid = true, char symbol = '#')
        : base(x, y, width, height, symbol)
    {
        IsSolid = isSolid;
    }
}

public class MovingPlatform : MovableEntity
{
    public float MinX { get; }
    public float MaxX { get; }
    private int _dir = 1;

    public MovingPlatform(float x, float y, float width, float height, float minX, float maxX, float speed = 4f)
        : base(x, y, width, height, '=', speed)
    {
        MinX = minX;
        MaxX = maxX;
        Vel.X = speed;
    }

    public override void Update(float deltaTime)
    {
        Vel.X = _dir * Speed;
        Move(deltaTime);

        if (Pos.X <= MinX)
        {
            Pos.X = MinX;
            ReverseDirection();
        }
        else if (Pos.X + Width >= MaxX)
        {
            Pos.X = MaxX - Width;
            ReverseDirection();
        }
    }

    public void ReverseDirection()
    {
        _dir *= -1;
        Vel.X = _dir * Speed;
    }

    public void CarryPlayer(Player player, float deltaTime)
    {
        player.Pos.X += Vel.X * deltaTime;
    }
}

public class Trap : GameObject
{
    public int Damage { get; }

    public Trap(float x, float y, float width = 1f, float height = 1f, int damage = 1)
        : base(x, y, width, height, '^')
    {
        Damage = damage;
    }
}

public class Item : GameObject
{
    public int Points { get; }
    public bool Collected { get; set; }

    public Item(float x, float y, int points = 100)
        : base(x, y, 1f, 1f, '$')
    {
        Points = points;
    }

    public override void Draw(Screen screen, float camX)
    {
        if (!Collected && IsActive)
            base.Draw(screen, camX);
    }
}

public class Goal : GameObject
{
    public Goal(float x, float y)
        : base(x, y, 1f, 2f, 'F')
    {
    }
}

public class Enemy : MovableEntity
{
    public float MinX { get; }
    public float MaxX { get; }
    public bool Alive { get; private set; } = true;
    private int _dir = 1;

    public Enemy(float x, float y, float minX, float maxX, float speed = 3f)
        : base(x, y, 1f, 1f, 'E', speed)
    {
        MinX = minX;
        MaxX = maxX;
    }

    public override void Update(float deltaTime)
    {
        if (!Alive || !IsActive) return;

        Vel.X = _dir * Speed;
        Move(deltaTime);

        if (Pos.X <= MinX)
        {
            Pos.X = MinX;
            _dir = 1;
        }
        else if (Pos.X + Width >= MaxX)
        {
            Pos.X = MaxX - Width;
            _dir = -1;
        }
    }

    public void Stomp()
    {
        Alive = false;
        IsActive = false;
    }

    public override void Draw(Screen screen, float camX)
    {
        if (Alive && IsActive)
            base.Draw(screen, camX);
    }
}
