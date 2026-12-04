// 콘솔 16색 가운데 가장 가까운 색을 고른다
// RGB 값은 Windows 콘솔 기본 색 구성(Campbell). 배열 순서 = ConsoleColor 번호
static class ConsolePalette
{
    public static readonly Rgb Transparent = new Rgb(255, 0, 255);   // 이 색은 그리지 않는다
 
    private static readonly Rgb[] Colors =
    {
        new Rgb(12, 12, 12),     // 0 Black
        new Rgb(0, 55, 218),     // 1 DarkBlue
        new Rgb(19, 161, 14),    // 2 DarkGreen
        new Rgb(58, 150, 221),   // 3 DarkCyan
        new Rgb(197, 15, 31),    // 4 DarkRed
        new Rgb(136, 23, 152),   // 5 DarkMagenta
        new Rgb(193, 156, 0),    // 6 DarkYellow
        new Rgb(204, 204, 204),  // 7 Gray
        new Rgb(118, 118, 118),  // 8 DarkGray
        new Rgb(59, 120, 255),   // 9 Blue
        new Rgb(22, 198, 12),    // 10 Green
        new Rgb(97, 214, 214),   // 11 Cyan
        new Rgb(231, 72, 86),    // 12 Red
        new Rgb(180, 0, 158),    // 13 Magenta
        new Rgb(249, 241, 165),  // 14 Yellow
        new Rgb(242, 242, 242),  // 15 White
    };
     // 투명색이면 null
    public static ConsoleColor? Match(Rgb c)
    {
        if (c == Transparent) return null;
        int best = 0;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < Colors.Length; i++)
        {
            int dr = c.R - Colors[i].R;
            int dg = c.G - Colors[i].G;
            int db = c.B - Colors[i].B;
            int distance = dr * dr + dg * dg + db * db;   // 색 공간에서 거리의 제곱
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        return (ConsoleColor)best;
    }
}