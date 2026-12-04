using ConsoleEngine;
 
// 읽은 그림. 색은 만들 때 한 번만 콘솔 색으로 바꿔 둔다 (null = 투명)
class PixelImage
{
    public const char Block = '█';       // █ (키보드로 칠 수 없어 코드로 적는다)
 
    private readonly ConsoleColor?[,] _colors;
 
    public PixelImage(Rgb[,] pixels)
    {
        Height = pixels.GetLength(0);
        Width = pixels.GetLength(1);
        _colors = new ConsoleColor?[Height, Width];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _colors[y, x] = ConsolePalette.Match(pixels[y, x]);
    }
 
    public int Width { get; }
    public int Height { get; }
 
    public ConsoleColor? GetColor(int x, int y)
    {
        return _colors[y, x];
    }
     // 그림의 firstRow번째 줄부터 rowCount줄을 (left, top) 칸에 그린다. 픽셀 하나 = 두 칸
    public void Draw(Screen screen, int left, int top, int firstRow, int rowCount, int layer)
    {
        int lastRow = Math.Min(Height, firstRow + rowCount);
        for (int y = firstRow; y < lastRow; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                ConsoleColor? color = _colors[y, x];
                if (color == null) continue;                          // 투명은 건너뛴다
                int row = top + y - firstRow;
                screen.Draw(left + x * 2, row, Block, color.Value, layer);
                screen.Draw(left + x * 2 + 1, row, Block, color.Value, layer);
            }
        }
    }
}