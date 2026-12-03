using System;
using System.Text;

namespace ConsoleEngine;

public class AsciiCanvas
{
    private readonly char[,] _buffer;

    public int Width { get; }
    public int Height { get; }

    public AsciiCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        _buffer = new char[height, width];
        Clear();
    }

    /// <summary>캔버스의 모든 칸을 공백(' ')으로 초기화한다.</summary>
    public void Clear()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _buffer[y, x] = ' ';
    }

    /// <summary>특정 좌표에 한 글자를 찍는다. 캔버스 밖이면 무시한다.</summary>
    public void SetChar(int x, int y, char c)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _buffer[y, x] = c;
    }

    /// <summary>Shape를 지정한 (startX, startY) 위치에 그린다. 공백 칸은 덮어쓰지 않는다.</summary>
    public void Draw(Shape shape, int startX, int startY)
    {
        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (shape.IsFilled(x, y))
                {
                    SetChar(startX + x, startY + y, shape.GetChar(x, y));
                }
            }
        }
    }

    /// <summary>현재 캔버스 상태를 문자열로 변환한다.</summary>
    public string Render()
    {
        var sb = new StringBuilder();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(_buffer[y, x]);
            }
            if (y < Height - 1) sb.AppendLine();
        }
        return sb.ToString();
    }

    /// <summary>콘솔 화면에 아스키 아트를 출력한다.</summary>
    public void Print()
    {
        Console.WriteLine(Render());
    }
}
