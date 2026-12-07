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

/// <summary>오브젝트 위치(왼쪽 위)에 스프라이트를 그린다. (v0.10.0)</summary>
public class SpriteRenderer : Component
{
    public SpriteRenderer(Sprite sprite, ConsoleColor color = Screen.DefaultColor, int layer = 0)
    {
        Sprite = sprite;
        Color = color;
        Layer = layer;
    }

    public Sprite Sprite { get; set; }
    public ConsoleColor Color { get; set; }
    public int Layer { get; set; }

    public override void Render(Screen screen)
    {
        screen.DrawSprite((int)MathF.Floor(Owner.X), (int)MathF.Floor(Owner.Y), Sprite, Color, Layer);
    }
}

/// <summary>흐른 시간으로 애니메이션 프레임을 골라 그린다. (v0.10.0)</summary>
public class Animator : Component
{
    public Animator(SpriteAnimation animation, ConsoleColor color = Screen.DefaultColor, int layer = 0)
    {
        Animation = animation;
        Color = color;
        Layer = layer;
    }

    public SpriteAnimation Animation { get; private set; }
    public float Time { get; private set; }
    public ConsoleColor Color { get; set; }
    public int Layer { get; set; }

    public bool IsFinished
    {
        get { return Animation.IsFinishedAt(Time); }
    }

    /// <summary>다른 애니메이션으로 바꾸고 처음부터 튼다.</summary>
    public void Play(SpriteAnimation animation)
    {
        Animation = animation;
        Time = 0f;
    }
    public override void Update(float deltaTime)
    {
        Time += deltaTime;
        if (Animation.Loop && Time >= Animation.Duration)
            Time -= Animation.Duration;            // 반복이면 한 바퀴만큼 빼서 수를 작게 유지
    }

    public override void Render(Screen screen)
    {
        Sprite frame = Animation.FrameAt(Time);
        screen.DrawSprite((int)MathF.Floor(Owner.X), (int)MathF.Floor(Owner.Y), frame, Color, Layer);
    }

    public override void Reset()
    {
        Time = 0f;                                 // 풀에서 다시 꺼내면 처음부터
    }
}