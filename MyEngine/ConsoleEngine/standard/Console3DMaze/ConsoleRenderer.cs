using System;
using System.Text;

namespace Console3DMaze
{
    public class ConsoleRenderer
    {
        public int Width { get; }
        public int Height { get; }

        private readonly char[,] _charBuffer;
        private readonly ConsoleColor[,] _fgBuffer;
        private readonly ConsoleColor[,] _bgBuffer;
        public readonly float[] DepthBuffer;

        public ConsoleRenderer(int width, int height)
        {
            Width = width;
            Height = height;
            _charBuffer = new char[height, width];
            _fgBuffer = new ConsoleColor[height, width];
            _bgBuffer = new ConsoleColor[height, width];
            DepthBuffer = new float[width];

            Console.CursorVisible = false;
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    Console.SetWindowSize(Math.Min(width, Console.LargestWindowWidth), Math.Min(height + 1, Console.LargestWindowHeight));
                    Console.SetBufferSize(width, height + 1);
                }
            }
            catch
            {
                // 터미널 환경에 따라 크기 조절 예외 무시
            }
        }

        public void Clear(char ch = ' ', ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _charBuffer[y, x] = ch;
                    _fgBuffer[y, x] = fg;
                    _bgBuffer[y, x] = bg;
                }
            }
            Array.Fill(DepthBuffer, float.MaxValue);
        }

        public void SetPixel(int x, int y, char ch, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return;
            _charBuffer[y, x] = ch;
            _fgBuffer[y, x] = fg;
            _bgBuffer[y, x] = bg;
        }

        public void DrawText(int x, int y, string text, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
        {
            for (int i = 0; i < text.Length; i++)
            {
                SetPixel(x + i, y, text[i], fg, bg);
            }
        }

        public void Present()
        {
            Console.SetCursorPosition(0, 0);
            ConsoleColor currentFg = _fgBuffer[0, 0];
            ConsoleColor currentBg = _bgBuffer[0, 0];
            Console.ForegroundColor = currentFg;
            Console.BackgroundColor = currentBg;

            StringBuilder sb = new StringBuilder(Width);

            for (int y = 0; y < Height; y++)
            {
                sb.Clear();
                for (int x = 0; x < Width; x++)
                {
                    ConsoleColor fg = _fgBuffer[y, x];
                    ConsoleColor bg = _bgBuffer[y, x];

                    if (fg != currentFg || bg != currentBg)
                    {
                        if (sb.Length > 0)
                        {
                            Console.Write(sb.ToString());
                            sb.Clear();
                        }
                        currentFg = fg;
                        currentBg = bg;
                        Console.ForegroundColor = currentFg;
                        Console.BackgroundColor = currentBg;
                    }
                    sb.Append(_charBuffer[y, x]);
                }
                if (sb.Length > 0)
                {
                    Console.Write(sb.ToString());
                }
                if (y < Height - 1)
                {
                    Console.WriteLine();
                }
            }
            Console.ResetColor();
        }
    }
}
