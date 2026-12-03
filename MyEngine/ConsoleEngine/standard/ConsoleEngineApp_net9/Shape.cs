namespace ConsoleEngine;

public class Shape
{
    private readonly string[] _lines;

    public int Width { get; }
    public int Height => _lines.Length;

    public Shape(string[] lines)
    {
        _lines = lines;
        int maxW = 0;
        foreach (var line in _lines)
        {
            if (line.Length > maxW) maxW = line.Length;
        }
        Width = maxW;
    }

    public bool IsFilled(int x, int y)
    {
        if (y < 0 || y >= Height || x < 0 || x >= _lines[y].Length) return false;
        return _lines[y][x] != ' ';
    }

    public char GetChar(int x, int y)
    {
        if (y < 0 || y >= Height || x < 0 || x >= _lines[y].Length) return ' ';
        return _lines[y][x];
    }
}
