using ConsoleEngine;
 
// 폴더 뷰어: ←/→ 그림 넘기기, ↑/↓ 큰 그림 위아래로, R 다시 읽기, Esc 끝내기
class ViewerScene : Scene
{
    public const int Width = 70;                 // 32픽셀 × 2칸 = 64칸 + 여백
    public const int Height = 28;                // 기본 창(30줄)보다 작게
    private const int ImageTop = 2;              // 그림 칸의 첫 줄
    private const int ImageRows = Height - 4;    // 그림에 쓰는 줄 수 (24)
    private const int BackLayer = 0, ImageLayer = 1, TextLayer = 2;
 
    private readonly string _folder;
    private List<ImageEntry> _entries = new List<ImageEntry>();
    private int _index;
    private int _scroll;                         // 그림의 몇째 줄부터 보이나
 
    public ViewerScene(string folder)
    {
        _folder = folder;
        Reload();
    }
 
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) QuitGame();
        if (key == ConsoleKey.R) Reload();
        if (_entries.Count == 0) return;
        if (key == ConsoleKey.RightArrow) Show(_index + 1);
        if (key == ConsoleKey.LeftArrow) Show(_index - 1);
        if (key == ConsoleKey.DownArrow) _scroll = Math.Min(_scroll + 1, MaxScroll());
        if (key == ConsoleKey.UpArrow) _scroll = Math.Max(_scroll - 1, 0);
    }
    private void Reload()
{
    _entries = ImageFolder.Load(_folder);
    _index = Math.Clamp(_index, 0, Math.Max(0, _entries.Count - 1));
    _scroll = 0;
}
 
private void Show(int index)
{
    _index = (index + _entries.Count) % _entries.Count;    // 끝에서 처음으로 돈다
    _scroll = 0;
}
 
private int MaxScroll()
{
    PixelImage? image = _entries[_index].Image;
    return image == null ? 0 : Math.Max(0, image.Height - ImageRows);
}
public override void Render(Screen screen)
    {
        screen.DrawText(0, Height - 1, "<- -> image  Up Down scroll  R reload  Esc quit", ConsoleColor.DarkGray, TextLayer);
        if (_entries.Count == 0)
        {
            screen.DrawText(0, 0, "No .bmp files in the Images folder", ConsoleColor.Yellow, TextLayer);
            screen.DrawText(0, ImageTop, "Add 16x16 or 32x32 24-bit BMP files and press R", ConsoleColor.Gray, TextLayer);
            return;
        }
        ImageEntry entry = _entries[_index];
        string title = $"[{_index + 1}/{_entries.Count}] {Ascii(entry.FileName)}";
        PixelImage? image = entry.Image;
        if (image == null)
        {
            screen.DrawText(0, 0, title, ConsoleColor.White, TextLayer);
            screen.DrawText(0, ImageTop, "cannot read: " + entry.Error, ConsoleColor.Red, TextLayer);
            return;
        }
        int rows = Math.Min(image.Height, ImageRows);
        int left = (Width - image.Width * 2) / 2;                  // 가로 가운데
        int top = ImageTop + (ImageRows - rows) / 2;               // 세로 가운데
        for (int y = 0; y < rows; y++)                              // 투명한 곳에 보일 점
            for (int x = 0; x < image.Width; x++)
                screen.Draw(left + x * 2, top + y, '.', ConsoleColor.DarkGray, BackLayer);
        image.Draw(screen, left, top, _scroll, rows, ImageLayer);
        title += $"  {image.Width}x{image.Height}";
        if (MaxScroll() > 0) title += $"  rows {_scroll + 1}-{_scroll + rows} of {image.Height}";
        screen.DrawText(0, 0, title, ConsoleColor.White, TextLayer);
    }
 
    // 한글은 콘솔에서 두 칸을 차지해 줄이 밀린다. ASCII 밖의 글자는 ?로
    private static string Ascii(string text)
    {
        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
            if (chars[i] > '~') chars[i] = '?';
        return new string(chars);
    }
}