namespace ConsoleEngine;

/// <summary>게임의 한 장면(타이틀·플레이·결과…). SceneManager가 부른다. (v0.5.0)</summary>
public abstract class Scene
{
    internal SceneRequest Request;      // 이번 프레임에 받은 전환 요청
    internal Scene? NextScene;
    public Camera? Camera { get; set; }

    /// <summary>이 장면만의 키 → 명령 표.</summary>
    protected KeyMap Keys { get; } = new KeyMap();
    
    /// <summary>이 장면의 오브젝트들.
    public World World { get; } = new World();

    /// <summary>스택에 올라올 때 한 번.</summary>
    public virtual void Enter() { }

    /// <summary>스택에서 내려갈 때 한 번.</summary>
    public virtual void Exit() { Console.Clear(); }

    /// <summary>Keys에 묶이지 않은 키. 맨 위 장면만 받는다.</summary>
    public virtual void Input(ConsoleKey key) { }

    /// <summary>장면의 규칙 (생성·점수·전환). 오브젝트 갱신은 World가 따로 한다. (v0.6.0: abstract → virtual)</summary>
    public virtual void Update(float deltaTime) { }

    /// <summary>오브젝트 위에 덧그릴 것 (점수·안내 글). (v0.6.0: abstract → virtual)</summary>
    public virtual void Render(Screen screen) { }
    // 전환은 바로 하지 않고 요청만 남긴다. 이번 프레임의 Update가 끝나면 SceneManager가 처리한다.
    protected void ChangeTo(Scene next)
    {
        Request = SceneRequest.Change;
        NextScene = next;
    }

    protected void PushScene(Scene next)
    {
        Request = SceneRequest.Push;
        NextScene = next;
    }

    protected void PopScene()
    {
        Request = SceneRequest.Pop;
        NextScene = null;
    }

    protected void QuitGame()
    {
        Request = SceneRequest.Quit;
        NextScene = null;
    }
    internal void HandleKey(ConsoleKey key)
    {
        if (!Keys.Handle(key)) Input(key);
    }
}

internal enum SceneRequest { None, Change, Push, Pop, Quit }