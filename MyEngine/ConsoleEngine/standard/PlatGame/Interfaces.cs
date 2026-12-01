namespace PlatformerGame;

public interface IUpdatable
{
    bool IsActive { get; set; }
    void Update(float deltaTime);
}

public interface ICollidable
{
    RectF Bounds { get; }
    bool CheckAABB(ICollidable other);
}

public interface ICoyoteJumpable
{
    float CoyoteDurationMs { get; }
    float CoyoteTimerMs { get; set; }
    bool CanCoyoteJump();
}
