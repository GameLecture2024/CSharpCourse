using System.Collections;

namespace ConsoleEngine;

/// <summary>한 장면의 오브젝트 목록. 추가는 다음 Update 처음에, 삭제는 Update 끝에 한다. (v0.6.0)</summary>
public class World : IEnumerable<GameObject>
{
    private readonly List<GameObject> _objects = new List<GameObject>();
    private readonly List<GameObject> _added = new List<GameObject>();
    private readonly List<BoxCollider> _colliders = new List<BoxCollider>();   // 매 프레임 다시 채운다

    /// <summary>지금 들어 있는 수. Add한 것은 다음 Update부터 센다.</summary>
    public int Count
    {
        get { return _objects.Count; }
    }

    public GameObject Add(GameObject obj)
    {
        _added.Add(obj);                     // 도는 중에 목록을 바꾸지 않으려고 미뤄 둔다
        return obj;
    }

    public GameObject? Find(string name)
    {
        foreach (GameObject obj in _objects)
            if (obj.Name == name && !obj.IsDestroyed) return obj;
        return null;
    }
    public void Update(float deltaTime)
    {
        _objects.AddRange(_added);                     // ① 새 오브젝트 합류
        _added.Clear();
        foreach (GameObject obj in _objects)           // ② 갱신
            if (!obj.IsDestroyed) obj.Update(deltaTime);
        Collide();                                     // ③ 충돌 (v0.7.0)
        for (int i = _objects.Count - 1; i >= 0; i--)  // ④ 지운 것 빼기 (뒤에서부터)
        {
            GameObject obj = _objects[i];
            if (!obj.IsDestroyed) continue;
            _objects.RemoveAt(i);
            obj.NotifyRemoved();                       // 풀로 돌아갈 기회 (v0.8.0)
        }
        foreach (GameObject obj in _objects) obj.Settle();   // ⑤ 이번 위치를 기억
    }

    /// <summary>충돌 상자가 있는 모든 쌍을 비교한다 — n개면 n(n−1)/2번.</summary>
    private void Collide()
    {
        _colliders.Clear();
        foreach (GameObject obj in _objects)
        {
            if (obj.IsDestroyed) continue;
            BoxCollider? collider = obj.GetComponent<BoxCollider>();
            if (collider != null) _colliders.Add(collider);
        }
        for (int i = 0; i < _colliders.Count; i++)
        {
            for (int j = i + 1; j < _colliders.Count; j++)
            {
                BoxCollider a = _colliders[i];
                BoxCollider b = _colliders[j];
                if (a.Owner.IsDestroyed || b.Owner.IsDestroyed) continue;   // 방금 지워진 것은 건너뛴다
                if (!a.Bounds.Overlaps(b.Bounds)) continue;
                if (a.IsSolid && !b.IsSolid) b.Owner.UndoMove();   // 벽이면 이동 취소
                if (b.IsSolid && !a.IsSolid) a.Owner.UndoMove();
                a.Owner.NotifyCollision(b.Owner);                  // 둘 다에게 알린다
                b.Owner.NotifyCollision(a.Owner);
            }
        }
    }

    public void Render(Screen screen)
    {
        foreach (GameObject obj in _objects)
            if (!obj.IsDestroyed) obj.Render(screen);
    }

    public void Clear()
    {
        _objects.Clear();
        _added.Clear();
    }
    public IEnumerator<GameObject> GetEnumerator()
    {
        foreach (GameObject obj in _objects) yield return obj;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}