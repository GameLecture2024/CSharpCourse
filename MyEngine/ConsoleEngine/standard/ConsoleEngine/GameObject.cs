namespace ConsoleEngine;

/// <summary>위치와 컴포넌트 목록만 가진 그릇. 행동은 붙인 컴포넌트가 정한다. (v0.6.0)</summary>
public class GameObject
{
    private readonly List<Component> _components = new List<Component>();

    public GameObject(string name, float x = 0f, float y = 0f)
    {
        Name = name;
        X = x;
        Y = y;
        PreviousX = x;
        PreviousY = y;
    }

    public string Name { get; }
    public float X { get; set; }
    public float Y { get; set; }
    /// <summary>지난 프레임이 끝났을 때의 위치. 벽에 막히면 여기로 돌아간다. (v0.7.0)</summary>
    public float PreviousX { get; private set; }
    public float PreviousY { get; private set; }
    public bool IsDestroyed { get; private set; }

    public T AddComponent<T>(T component) where T : Component
    {
        component.Owner = this;
        _components.Add(component);
        return component;
    }
    /// <summary>T이거나 T를 상속한 첫 컴포넌트. 없으면 null.</summary>
    public T? GetComponent<T>() where T : Component
    {
        foreach (Component c in _components)
        {
            T? found = c as T;
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>표시만 한다. 이번 World.Update가 끝날 때 빠진다.</summary>
    public void Destroy()
    {
        IsDestroyed = true;
    }

    /// <summary>풀에서 꺼낸 오브젝트를 다시 쓴다: 지움 표시를 풀고 위치와 컴포넌트를 처음으로. (v0.8.0)</summary>
    public void Revive(float x, float y)
    {
        IsDestroyed = false;
        X = x;
        Y = y;
        PreviousX = x;
        PreviousY = y;
        foreach (Component c in _components) c.Reset();
    }

    // ... Update · Render 그대로

    internal void NotifyRemoved()
    {
        foreach (Component c in _components) c.OnRemoved();
    }

    internal void Update(float deltaTime)
    {
        foreach (Component c in _components) c.Update(deltaTime);
    }

    internal void Render(Screen screen)
    {
        foreach (Component c in _components) c.Render(screen);
    }

    internal void NotifyCollision(GameObject other)
    {
        foreach (Component c in _components)
        {
            ICollisionListener? listener = c as ICollisionListener;
            listener?.OnCollision(other);
        }
    }

    /// <summary>벽에 막혀 이동을 취소한다. (v0.7.0)</summary>
    internal void UndoMove()
    {
        X = PreviousX;
        Y = PreviousY;
    }

    /// <summary>프레임 끝: 지금 위치를 지난 위치로 기억한다. (v0.7.0)</summary>
    internal void Settle()
    {
        PreviousX = X;
        PreviousY = Y;
    }
}