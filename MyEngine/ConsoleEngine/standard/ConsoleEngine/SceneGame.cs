namespace ConsoleEngine;

/// <summary>장면으로 이루어진 게임. 첫 장면을 넘기고 Run하면 된다. (v0.5.0)</summary>
public class SceneGame : GameBase
{
    private readonly SceneManager _scenes = new SceneManager();

    public SceneGame(int width, int height, Scene firstScene, int framesPerSecond = 20)
        : base(width, height, framesPerSecond)
    {
        _scenes.Push(firstScene);
    }

    public SceneManager Scenes
    {
        get { return _scenes; }
    }

    protected override void Input(ConsoleKey key)
    {
        _scenes.HandleKey(key);
    }
    protected override void Update(float deltaTime)
    {
        _scenes.Update(deltaTime);
        if (_scenes.QuitRequested || _scenes.Count == 0) Quit();   // 장면이 다 빠지면 끝
    }

    protected override void Render(Screen screen)
    {
        _scenes.Render(screen);
    }
}