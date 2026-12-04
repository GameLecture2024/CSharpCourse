namespace ConsoleEngine;

/// <summary>GameObject에 붙이는 기능 하나 (그리기, 움직이기…). (v0.6.0)</summary>
public abstract class Component
{
    /// <summary>붙어 있는 오브젝트. AddComponent가 채운다 — 붙이기 전에는 쓰지 않는다.</summary>
    public GameObject Owner { get; internal set; } = null!;

    public virtual void Update(float deltaTime) { }

    public virtual void Render(Screen screen) { }

    /// <summary>오브젝트가 World에서 빠질 때 한 번. (v0.8.0)</summary>
    public virtual void OnRemoved() { }

    /// <summary>풀에서 다시 꺼낼 때 상태를 처음으로 되돌린다. (v0.8.0)</summary>
    public virtual void Reset() { }
}