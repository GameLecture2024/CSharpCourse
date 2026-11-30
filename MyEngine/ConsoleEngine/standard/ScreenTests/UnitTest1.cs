using ConsoleEngine;

namespace EngineTests;

public class ScreenTests
{
    [Fact]
    public void Draw_PutsCharAtPosition()
    {
        var screen = new Screen(10, 5);       // 준비 (Arrange)

        screen.Draw(3, 2, '@');               // 실행 (Act)

        Assert.Equal('@', screen.GetChar(3, 2));   // 확인 (Assert)
    }

    [Fact]
    public void NewScreen_IsBlank()
    {
        var screen = new Screen(10, 5);

        Assert.Equal(' ', screen.GetChar(0, 0));
    }
    [Fact]
    public void Draw_OutsideScreen_IsIgnored()
    {
        var screen = new Screen(10, 5);

        screen.Draw(-1, 0, '@');
        screen.Draw(10, 4, '@');

        Assert.Equal(' ', screen.GetChar(0, 0));
        Assert.Equal(' ', screen.GetChar(9, 4));
    }

    [Fact]
    public void DrawText_StopsAtRightEdge()
    {
        var screen = new Screen(5, 1);

        screen.DrawText(3, 0, "ABC");

        Assert.Equal('A', screen.GetChar(3, 0));
        Assert.Equal('B', screen.GetChar(4, 0));
    }

    [Fact]
    public void Clear_ErasesEverything()
    {
        var screen = new Screen(10, 5);
        screen.DrawText(0, 0, "HELLO");

        screen.Clear();

        Assert.Equal(' ', screen.GetChar(0, 0));
    }
}
