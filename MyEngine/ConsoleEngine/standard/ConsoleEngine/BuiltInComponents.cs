namespace ConsoleEngine;

/// <summary>오브젝트 위치에 글자 하나를 그린다. (v0.6.0, 색·레이어 v0.9.0)</summary>
public class CharRenderer : Component
{
    public CharRenderer(char glyph, ConsoleColor color = Screen.DefaultColor, int layer = 0)
    {
        Glyph = glyph;
        Color = color;
        Layer = layer;
    }

    public char Glyph { get; set; }
    public ConsoleColor Color { get; set; }
    public int Layer { get; set; }

    public override void Render(Screen screen)
    {
        // (int)는 0 쪽으로 자르므로 -0.5가 0이 된다. 내림(Floor)이라야 칸이 일정하다
        screen.Draw((int)MathF.Floor(Owner.X), (int)MathF.Floor(Owner.Y), Glyph, Color, Layer);
    }
}

/// <summary>초당 VelocityX·VelocityY칸씩 오브젝트를 옮긴다. (v0.6.0)</summary>
public class Mover : Component
{
    public Mover(float velocityX, float velocityY)
    {
        VelocityX = velocityX;
        VelocityY = velocityY;
    }

    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public override void Update(float deltaTime)
    {
        Owner.X += VelocityX * deltaTime;
        Owner.Y += VelocityY * deltaTime;
    }
}