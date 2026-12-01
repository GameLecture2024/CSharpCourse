using ConsoleEngine;

namespace EngineTests;

/// <summary>실행 횟수만 세는 가짜 명령. 테스트에서 "불렸는가"를 확인한다.</summary>
class CountingCommand : ICommand
{
    public int Count;

    public void Execute() { Count++; }
}

public class KeyMapTests
{
    [Fact]
    public void Handle_BoundKey_ExecutesCommand()
    {
        var keys = new KeyMap();
        var jump = new CountingCommand();
        keys.Bind(ConsoleKey.Spacebar, jump);

        bool handled = keys.Handle(ConsoleKey.Spacebar);

        Assert.True(handled);
        Assert.Equal(1, jump.Count);
    }
    [Fact]
    public void Handle_UnboundKey_ReturnsFalse()
    {
        var keys = new KeyMap();

        Assert.False(keys.Handle(ConsoleKey.A));
    }

    [Fact]
    public void Bind_SameKeyAgain_ReplacesCommand()
    {
        var keys = new KeyMap();
        var first = new CountingCommand();
        var second = new CountingCommand();
        keys.Bind(ConsoleKey.A, first);
        keys.Bind(ConsoleKey.A, second);

        keys.Handle(ConsoleKey.A);

        Assert.Equal(0, first.Count);
        Assert.Equal(1, second.Count);
    }
    [Fact]
    public void Rebind_MovesCommandToNewKey()
    {
        var keys = new KeyMap();
        var left = new CountingCommand();
        keys.Bind(ConsoleKey.LeftArrow, left);

        keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);

        Assert.False(keys.IsBound(ConsoleKey.LeftArrow));
        keys.Handle(ConsoleKey.A);
        Assert.Equal(1, left.Count);
    }
}
//public class InputStateTests
//{
//    [Fact]
//    public void WasPressed_TrueOnlyForThisFrame()
//    {
//        var input = new InputState();
//        input.Add(ConsoleKey.Spacebar);         // internal — InternalsVisibleTo 덕분에 보인다

//        Assert.True(input.WasPressed(ConsoleKey.Spacebar));

//        input.BeginFrame();                     // 다음 프레임
//        Assert.False(input.WasPressed(ConsoleKey.Spacebar));
//    }

//    [Fact]
//    public void CountPressed_CountsKeyRepeats()
//    {
//        var input = new InputState();
//        input.Add(ConsoleKey.RightArrow);
//        input.Add(ConsoleKey.RightArrow);
//        input.Add(ConsoleKey.LeftArrow);

//        Assert.Equal(2, input.CountPressed(ConsoleKey.RightArrow));
//    }
//}