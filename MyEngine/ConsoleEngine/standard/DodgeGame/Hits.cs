using ConsoleEngine;

// 플레이어가 돌에 맞으면 게임 오버 (v0.7.0)
class PlayerHit : Component, ICollisionListener
{
    private readonly PlayScene _scene;

    public PlayerHit(PlayScene scene)
    {
        _scene = scene;
    }

    public void OnCollision(GameObject other)
    {
        if (other.Name == "rock") _scene.GameOver();      // 규칙 4
    }
}

// 돌이 기둥에 닿으면 부서진다 (v0.7.0)
class RockHit : Component, ICollisionListener
{
    public void OnCollision(GameObject other)
    {
        if (other.Name == "wall") Owner.Destroy();
    }
}