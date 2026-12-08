namespace ConsoleEngine;

/// <summary>장면을 Stack에 쌓는다. 맨 위 장면만 입력·갱신을 받고, 그리기는 아래부터 모두. (v0.5.0)</summary>
public class SceneManager
{
    private readonly Stack<Scene> _stack = new Stack<Scene>();

    public int Count
    {
        get { return _stack.Count; }
    }

    /// <summary>맨 위 장면. 비었으면 null.</summary>
    public Scene? Current
    {
        get { return _stack.Count > 0 ? _stack.Peek() : null; }
    }

    public bool QuitRequested { get; private set; }

    public void Push(Scene scene)
    {
        _stack.Push(scene);
        scene.Enter();
    }
    public void Pop()
    {
        if (_stack.Count == 0) return;
        _stack.Pop().Exit();
    }

    /// <summary>맨 위 장면을 바꾼다 (Pop + Push).</summary>
    public void Change(Scene scene)
    {
        Pop();
        Push(scene);
    }

    public void HandleKey(ConsoleKey key)
    {
        Current?.HandleKey(key);
    }

    public void Update(float deltaTime)
    {
        Scene? top = Current;
        if (top == null) return;
        top.Update(deltaTime);             // 장면의 규칙 (새 오브젝트 Add 등)
        top.World.Update(deltaTime);       // 오브젝트들 (v0.6.0)
        ApplyRequest(top);
    }
    public void Render(Screen screen)
    {
        Scene[] scenes = _stack.ToArray();             // [0]이 맨 위
        for (int i = scenes.Length - 1; i >= 0; i--)   // 맨 아래부터 그려야 위 장면이 덮는다
        {
            Scene scene = scenes[i];
            if (scene.Camera != null) screen.SetView(scene.Camera);   // v0.11.0
            scene.World.Render(screen);        // 오브젝트 먼저 — 월드 좌표 (v0.6.0)
            screen.ResetView();
            scene.Render(screen);              // 그 위에 글자 — 화면 좌표
        }
    }
    private void ApplyRequest(Scene scene)
    {
        SceneRequest request = scene.Request;
        Scene? next = scene.NextScene;
        scene.Request = SceneRequest.None;
        scene.NextScene = null;
        if (request == SceneRequest.Change && next != null) Change(next);
        else if (request == SceneRequest.Push && next != null) Push(next);
        else if (request == SceneRequest.Pop) Pop();
        else if (request == SceneRequest.Quit) QuitRequested = true;
    }
}