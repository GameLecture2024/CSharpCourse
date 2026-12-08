namespace ConsoleEngine;

/// <summary>화면보다 큰 세계에서 보이는 부분을 정한다. X, Y = 보이는 영역의 왼쪽 위(월드 좌표). (v0.11.0)</summary>
public class Camera
{
    public Camera(int viewWidth, int viewHeight)
    {
        ViewWidth = viewWidth;
        ViewHeight = viewHeight;
    }

    public float X { get; set; }
    public float Y { get; set; }
    public int ViewWidth { get; }
    public int ViewHeight { get; }

    /// <summary>화면 가운데 이 크기의 상자 안에서는 따라가지 않는다 (데드존).</summary>
    public float DeadZoneWidth { get; set; } = 8f;
    public float DeadZoneHeight { get; set; } = 4f;

    /// <summary>대상이 데드존 밖으로 나간 만큼만 카메라를 옮긴다.</summary>
    public void Follow(float targetX, float targetY)
    {
        X += Excess(targetX - (X + ViewWidth / 2f), DeadZoneWidth / 2f);
        Y += Excess(targetY - (Y + ViewHeight / 2f), DeadZoneHeight / 2f);
    }

    /// <summary>offset이 ±half를 넘은 만큼. 안쪽이면 0.</summary>
    private static float Excess(float offset, float half)
    {
        if (offset > half) return offset - half;
        if (offset < -half) return offset + half;
        return 0f;
    }
    /// <summary>세계 밖이 보이지 않게 가장자리에서 멈춘다. 세계가 화면보다 작으면 0.</summary>
    public void ClampTo(int worldWidth, int worldHeight)
    {
        X = Math.Clamp(X, 0f, Math.Max(0f, worldWidth - ViewWidth));
        Y = Math.Clamp(Y, 0f, Math.Max(0f, worldHeight - ViewHeight));
    }

    /// <summary>월드 좌표 → 화면 좌표. 둘 다 내림해야 칸이 떨리지 않는다.</summary>
    public int ToScreenX(float worldX)
    {
        return (int)MathF.Floor(worldX) - (int)MathF.Floor(X);
    }

    public int ToScreenY(float worldY)
    {
        return (int)MathF.Floor(worldY) - (int)MathF.Floor(Y);
    }
}