namespace ConsoleEngine;

/// <summary>여러 줄 문자 그림. 공백은 투명 칸이라 뒤가 비친다. (v0.10.0)</summary>
public class Sprite
{
    private readonly string[] _rows;

    public Sprite(params string[] rows)
    {
        _rows = rows;
        Height = rows.Length;
        int width = 0;
        foreach (string row in rows)
            if (row.Length > width) width = row.Length;   // 가장 긴 줄이 너비
        Width = width;
    }

    public int Width { get; }
    public int Height { get; }
    /// <summary>(x, y) 칸의 글자. 줄이 짧아 비어 있는 칸도 공백(투명)이다.</summary>
    public char this[int x, int y]
    {
        get
        {
            if (y < 0 || y >= Height) return ' ';
            string row = _rows[y];
            if (x < 0 || x >= row.Length) return ' ';
            return row[x];
        }
    }
}

/// <summary>같은 크기의 프레임을 옆으로 이어 그린 한 장(시트)을 잘라 낸다. (v0.10.0)</summary>
public static class SpriteSheet
{
    public static Sprite[] Cut(int frameWidth, params string[] sheet)
    {
        int width = 0;
        foreach (string line in sheet)
            if (line.Length > width) width = line.Length;
        int count = (width + frameWidth - 1) / frameWidth;    // 올림 나눗셈
        var frames = new Sprite[count];
        for (int f = 0; f < count; f++)
        {
            int start = f * frameWidth;
            var rows = new string[sheet.Length];
            for (int y = 0; y < sheet.Length; y++)
            {
                string line = sheet[y];
                if (start >= line.Length) rows[y] = "";
                else rows[y] = line.Substring(start, Math.Min(frameWidth, line.Length - start));
            }
            frames[f] = new Sprite(rows);
        }
        return frames;
    }
}

/// <summary>프레임 목록과 한 프레임의 시간. 흐른 시간을 주면 보여 줄 프레임을 고른다. (v0.10.0)</summary>
public class SpriteAnimation
{
    private readonly Sprite[] _frames;

    public SpriteAnimation(Sprite[] frames, float frameTime, bool loop = true)
    {
        _frames = frames;
        FrameTime = frameTime;
        Loop = loop;
    }

    public int FrameCount
    {
        get { return _frames.Length; }
    }

    public float FrameTime { get; }
    public bool Loop { get; }
    /// <summary>한 바퀴의 길이(초).</summary>
    public float Duration
    {
        get { return FrameTime * _frames.Length; }
    }

    public int FrameIndexAt(float time)
    {
        int index = (int)(time / FrameTime);
        if (Loop) return index % _frames.Length;
        return Math.Min(index, _frames.Length - 1);   // 한 번만: 마지막 프레임에서 멈춘다
    }

    public Sprite FrameAt(float time)
    {
        return _frames[FrameIndexAt(time)];
    }

    public bool IsFinishedAt(float time)
    {
        return !Loop && time >= Duration;
    }
}