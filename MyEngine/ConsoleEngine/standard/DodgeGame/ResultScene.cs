using ConsoleEngine;

// 결과: 성공·실패와 버틴 시간. R은 다시, Enter·Esc는 타이틀로
class ResultScene : Scene
{
    private readonly bool _cleared;
    private readonly float _time;
    private readonly Scene _retry;

    public ResultScene(bool cleared, float time, Scene retry)
    {
        _cleared = cleared;
        _time = time;
        _retry = retry;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.R) ChangeTo(_retry);
        if (key == ConsoleKey.Enter || key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(9, 7, _cleared ? "CLEAR!" : "GAME OVER");
        screen.DrawText(9, 9, $"TIME {_time:0.0}s");
        screen.DrawText(5, 12, "R: retry  ENTER: title");
    }
}
