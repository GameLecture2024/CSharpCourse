namespace ConsoleEngine;

/// <summary>다 쓴 객체를 버리지 않고 모아 두었다가 다시 내준다. (v0.8.0)</summary>
public class Pool<T> where T : class
{
    private readonly Stack<T> _free = new Stack<T>();

    /// <summary>쉬고 있는 객체 수.</summary>
    public int FreeCount
    {
        get { return _free.Count; }
    }

    /// <summary>Get이 쉬고 있던 객체를 내준 횟수.</summary>
    public int ReuseCount { get; private set; }
    /// <summary>쉬고 있는 객체를 꺼낸다. 없으면 null — 그때만 새로 만든다.</summary>
    public T? Get()
    {
        if (_free.Count == 0) return null;
        ReuseCount++;
        return _free.Pop();
    }

    /// <summary>다 쓴 객체를 돌려받는다. 이미 들어 있으면 무시한다 (두 번 돌려주기 방지).</summary>
    public void Release(T item)
    {
        if (_free.Contains(item)) return;    // 하나씩 훑는다 — 풀이 작을 때만 괜찮다
        _free.Push(item);
    }
}

/// <summary>오브젝트가 World에서 빠질 때 pool로 돌려보낸다. (v0.8.0)</summary>
public class ReturnToPool : Component
{
    private readonly Pool<GameObject> _pool;

    public ReturnToPool(Pool<GameObject> pool)
    {
        _pool = pool;
    }

    public override void OnRemoved()
    {
        _pool.Release(Owner);
    }
}