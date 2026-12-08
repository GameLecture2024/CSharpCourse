namespace ConsoleEngine;

/// <summary>글자로 그린 지도. 칸마다 타일 글자 하나. (v0.11.0)</summary>
public class TileMap
{
    private readonly char[,] _tiles;

    public TileMap(params string[] rows)
    {
        Height = rows.Length;
        int width = 0;
        foreach (string row in rows)
            if (row.Length > width) width = row.Length;
        Width = width;
        _tiles = new char[Height, Width];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _tiles[y, x] = x < rows[y].Length ? rows[y][x] : ' ';   // 짧은 줄은 빈칸
    }
    public int Width { get; }
    public int Height { get; }

    /// <summary>벽으로 치는 타일 글자들.</summary>
    public string SolidTiles { get; set; } = "#";

    /// <summary>(x, y)의 타일. 지도 밖은 벽('#')으로 본다 — 밖으로 걸어 나가지 못하게.</summary>
    public char GetTile(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return '#';
        return _tiles[y, x];
    }

    public void SetTile(int x, int y, char tile)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _tiles[y, x] = tile;
    }

    public bool IsSolid(int x, int y)
    {
        return SolidTiles.Contains(GetTile(x, y));
    }
    /// <summary>상자가 덮는 칸 중에 벽이 하나라도 있으면 true.</summary>
    public bool Overlaps(Box box)
    {
        int left = (int)MathF.Floor(box.X);
        int right = (int)MathF.Ceiling(box.Right) - 1;     // 반열린 구간의 마지막 칸
        int top = (int)MathF.Floor(box.Y);
        int bottom = (int)MathF.Ceiling(box.Bottom) - 1;
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                if (IsSolid(x, y)) return true;
        return false;
    }

    /// <summary>타일 글자 하나의 첫 위치 (출발점 'S' 같은 표시). 없으면 (-1, -1).</summary>
    public (int X, int Y) Find(char tile)
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (_tiles[y, x] == tile) return (x, y);
        return (-1, -1);
    }
}

/// <summary>지도에서 화면에 보이는 칸만 그린다. 지도의 왼쪽 위 = 오브젝트 위치. (v0.11.0)</summary>
public class TileMapRenderer : Component
{
    public TileMapRenderer(TileMap map, int layer = 0)
    {
        Map = map;
        Layer = layer;
    }

    public TileMap Map { get; }
    public int Layer { get; set; }

    /// <summary>타일 글자별 색. 없는 글자는 기본색.</summary>
    public Dictionary<char, ConsoleColor> Colors { get; } = new Dictionary<char, ConsoleColor>();
    public override void Render(Screen screen)
    {
        int ox = (int)MathF.Floor(Owner.X);
        int oy = (int)MathF.Floor(Owner.Y);
        int left = Math.Max(0, screen.ViewX - ox);                       // 보이는 범위만
        int right = Math.Min(Map.Width, screen.ViewX - ox + screen.Width);
        int top = Math.Max(0, screen.ViewY - oy);
        int bottom = Math.Min(Map.Height, screen.ViewY - oy + screen.Height);
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                char tile = Map.GetTile(x, y);
                if (tile == ' ') continue;
                ConsoleColor color = Colors.TryGetValue(tile, out ConsoleColor c) ? c : Screen.DefaultColor;
                screen.DrawWorld(ox + x, oy + y, tile, color, Layer);
            }
        }
    }
}