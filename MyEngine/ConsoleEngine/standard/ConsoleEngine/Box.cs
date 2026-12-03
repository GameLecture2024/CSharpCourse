namespace ConsoleEngine;

/// <summary>축 정렬 사각형. 칸 단위 반열린 구간 [X, Right) × [Y, Bottom). (v0.7.0)</summary>
public readonly struct Box
{
    public Box(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }

    public float Right
    {
        get { return X + Width; }
    }

    public float Bottom
    {
        get { return Y + Height; }
    }

    /// <summary>겹치면 true. 옆 칸에 맞닿기만 한 것은 겹침이 아니다 (&lt; 비교).</summary>
    public bool Overlaps(Box other)
    {
        return X < other.Right && other.X < Right
            && Y < other.Bottom && other.Y < Bottom;
    }
}