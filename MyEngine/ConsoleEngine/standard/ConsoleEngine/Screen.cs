using System.Text;

namespace ConsoleEngine;

/// <summary>한 프레임을 그려 두는 문자 버퍼. Present 때 한 번에 출력한다.</summary>
public class Screen
{
    public const ConsoleColor DefaultColor = ConsoleColor.Gray;

    public readonly int Width;
    public readonly int Height;
    private readonly char[,] _cells;
    private readonly ConsoleColor[,] _colors;     // v0.9.0
    private readonly int[,] _layers;              // v0.9.0: 이 칸을 마지막으로 그린 레이어
    private readonly StringBuilder _frame = new StringBuilder();

    public Screen(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new char[height, width];
        _colors = new ConsoleColor[height, width];
        _layers = new int[height, width];
        Clear();
    }

    public void Clear()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = ' ';
                _colors[y, x] = DefaultColor;
                _layers[y, x] = int.MinValue;   // 어떤 레이어든 그릴 수 있게
            }
        }
    }

    /// <summary>(x, y)에 글자를 그린다. 이미 더 높은 레이어가 그린 칸은 덮지 않는다. (v0.9.0)</summary>
    public void Draw(int x, int y, char c, ConsoleColor color = DefaultColor, int layer = 0)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;  // 화면 밖은 무시
        if (layer < _layers[y, x]) return;                         // 낮은 레이어는 못 덮는다
        _cells[y, x] = c;
        _colors[y, x] = color;
        _layers[y, x] = layer;
    }
    /// <summary>(x, y)에 그려 둔 글자. 화면 밖이면 공백. (v0.2.1)</summary>
    public char GetChar(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return ' ';
        return _cells[y, x];
    }

    /// <summary>(x, y)에 그려 둔 글자색. 화면 밖이면 기본색. (v0.9.0)</summary>
    public ConsoleColor GetColor(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return DefaultColor;
        return _colors[y, x];
    }

    /// <summary>(x, y)부터 한 글자씩 오른쪽으로 그린다. 화면 밖 글자는 무시. (v0.2.0, #6)</summary>
    /// <param name="text">ASCII 문자만. 한글은 2칸을 차지해 줄이 밀린다 (ADR 0002)</param>
    public void DrawText(int x, int y, string text, ConsoleColor color = DefaultColor, int layer = 0)
    {
        for (int i = 0; i < text.Length; i++) Draw(x + i, y, text[i], color, layer);
    }

    /// <summary>스프라이트의 왼쪽 위를 (x, y)에 맞춰 그린다. 공백 칸은 건너뛴다(투명). (v0.10.0)</summary>
    public void DrawSprite(int x, int y, Sprite sprite, ConsoleColor color = DefaultColor, int layer = 0)
    {
        for (int sy = 0; sy < sprite.Height; sy++)
        {
            for (int sx = 0; sx < sprite.Width; sx++)
            {
                char c = sprite[sx, sy];
                if (c != ' ') Draw(x + sx, y + sy, c, color, layer);
            }
        }
    }

    /// <summary>카메라 위치(월드 좌표, 내림). DrawWorld가 이만큼 빼서 그린다. (v0.11.0)</summary>
    public int ViewX { get; private set; }
    public int ViewY { get; private set; }

    public void SetView(Camera camera)
    {
        ViewX = (int)MathF.Floor(camera.X);
        ViewY = (int)MathF.Floor(camera.Y);
    }

    public void ResetView()
    {
        ViewX = 0;
        ViewY = 0;
    }

    /// <summary>월드 좌표로 그린다: 화면 좌표 = 월드 좌표 − 카메라. (v0.11.0)</summary>
    public void DrawWorld(int x, int y, char c, ConsoleColor color = DefaultColor, int layer = 0)
    {
        Draw(x - ViewX, y - ViewY, c, color, layer);
    }

    public void DrawSpriteWorld(int x, int y, Sprite sprite, ConsoleColor color = DefaultColor, int layer = 0)
    {
        DrawSprite(x - ViewX, y - ViewY, sprite, color, layer);
    }

    /// <summary>Present가 글자색을 바꾸는 횟수. 공백은 어느 색으로 써도 같아서 세지 않는다. (v0.9.0)</summary>
    public int CountColorChanges()
    {
        return Walk(false);
    }


    internal void Present()
    {
        Console.SetCursorPosition(0, 0);   // 지우지 않고 덮어써서 깜빡임 방지
        Walk(true);
        Console.ResetColor();
    }

    /// <summary>버퍼를 왼쪽 위부터 훑는다. output이면 색이 바뀔 때마다 끊어서 출력한다.</summary>
    private int Walk(bool output)
    {
        int changes = 0;
        ConsoleColor current = DefaultColor;
        if (output) Console.ForegroundColor = current;
        _frame.Clear();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                char c = _cells[y, x];
                ConsoleColor color = _colors[y, x];
                if (c != ' ' && color != current)      // 공백이 아니고 색이 다를 때만
                {
                    changes++;
                    current = color;
                    if (output)
                    {
                        Console.Write(_frame.ToString());   // 지금까지 모은 글자를 쓰고
                        _frame.Clear();
                        Console.ForegroundColor = color;    // 색을 바꾼다
                    }
                }
                _frame.Append(c);
            }
            _frame.Append('\n');
        }
        if (output) Console.Write(_frame.ToString());
        return changes;
    }
}