using System.Diagnostics;

namespace ConsoleEngine;

/// <summary>콘솔 게임의 뼈대. 상속해서 Input·Update·Render를 채운다.</summary>
public abstract class GameBase
{
    /// <summary>델타 타임 상한(초). 한 프레임이 아무리 길어도 이만큼만 진행한다. (v0.3.0)</summary>
    public const float MaxDeltaTime = 0.1f;

    private readonly Screen _screen;
    private readonly int _frameMs;
    private readonly FrameStats _frameStats = new FrameStats();   // 프레임 전체 (대기 포함)
    private readonly FrameStats _workStats = new FrameStats();    // 일한 시간 (대기 빼고)
    private readonly InputState _keyboard = new InputState();     // v0.4.0
    private readonly KeyMap _keys = new KeyMap();                 // v0.4.0
    private bool _quitRequested;

    /// <summary>이번 프레임에 눌린 키. Update에서 물어본다. (v0.4.0)</summary>
    protected InputState Keyboard
    {
        get { return _keyboard; }
    }

    /// <summary>키 → 명령 표. 묶인 키는 Input 대신 명령이 처리한다. (v0.4.0)</summary>
    protected KeyMap Keys
    {
        get { return _keys; }
    }

    protected GameBase(int width, int height, int framesPerSecond = 20)
    {
        _screen = new Screen(width, height);
        _frameMs = 1000 / framesPerSecond;
    }

    /// <summary>true면 오른쪽 위에 FPS와 작업 시간을 그린다. (v0.3.0)</summary>
    public bool ShowStats { get; set; }

    public void Run()
    {
        Console.CursorVisible = false;
        Console.Clear();
        var watch = Stopwatch.StartNew();
        float deltaTime = _frameMs / 1000f;          // 첫 프레임은 목표 시간으로
        while (true)
        {
            watch.Restart();
            _keyboard.BeginFrame();                    // ① 입력: 지난 프레임 키를 비우고
            while (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                _keyboard.Add(key);                    // 기록하고
                if (!_keys.Handle(key)) Input(key);    // 명령이 없으면 Input으로
            }
            if (_quitRequested) break;
            Update(deltaTime);                     // ② 갱신
            _screen.Clear();                       // ③ 렌더링
            Render(_screen);
            if (ShowStats) DrawStats(_screen);
            _screen.Present();
            float work = (float)watch.Elapsed.TotalSeconds;
            _workStats.Add(work);
            int wait = _frameMs - (int)(work * 1000f);
            if (wait > 0) Thread.Sleep(wait);          // ④ 대기

            float frame = (float)watch.Elapsed.TotalSeconds;
            watch.Restart();                           // 다음 프레임 재기 시작
            _frameStats.Add(frame);
            deltaTime = ClampDeltaTime(frame);         // 잰 시간을 다음 dt로
        }
        Console.CursorVisible = true;
    }

    /// <summary>잰 프레임 시간을 0 ~ MaxDeltaTime으로 자른다. (v0.3.0)</summary>
    public static float ClampDeltaTime(float seconds)
    {
        if (seconds < 0f) return 0f;
        if (seconds > MaxDeltaTime) return MaxDeltaTime;
        return seconds;
    }

    private void DrawStats(Screen screen)
    {
        float average = _frameStats.Average;
        float fps = average > 0f ? 1f / average : 0f;
        string text = $"FPS {fps:0} W {_workStats.Average * 1000f:0.0}ms";
        screen.DrawText(screen.Width - text.Length, 0, text, ConsoleColor.DarkGray, int.MaxValue);   // 맨 위 (v0.9.0)
    }

    protected void Quit() { _quitRequested = true; }

    /// <summary>키가 눌릴 때마다 엔진이 부른다. 한 프레임에 여러 번 올 수 있다.</summary>
    /// <param name="key">눌린 키. 예: ConsoleKey.LeftArrow</param>
    protected virtual void Input(ConsoleKey key) { }

    /// <summary>매 프레임 한 번. 게임 상태(위치·점수·충돌)를 바꾼다.</summary>
    /// <param name="deltaTime">한 프레임의 시간(초). 기본 0.05</param>
    protected abstract void Update(float deltaTime);

    /// <summary>매 프레임 한 번. 지금 상태를 screen에 그린다.</summary>
    /// <param name="screen">이번 프레임의 화면 버퍼</param>
    protected abstract void Render(Screen screen);
}
