namespace PlatformerGame;

public class Player : MovableEntity, ICoyoteJumpable
{
    public float JumpForce { get; } = -15f;
    public float Gravity { get; } = 36f;
    public bool IsGrounded { get; set; }

    public float CoyoteDurationMs => 50f;
    public float CoyoteTimerMs { get; set; }
    public float JumpBufferDurationMs => 100f;
    public float JumpBufferTimerMs { get; set; }

    public Player(float x, float y)
        : base(x, y, 1f, 1f, '@', 10f)
    {
    }

    public bool CanCoyoteJump() => IsGrounded || CoyoteTimerMs > 0f;

    public void UpdateCoyoteTimer(float deltaTime, bool wasGrounded)
    {
        float dtMs = deltaTime * 1000f;
        if (IsGrounded)
        {
            CoyoteTimerMs = CoyoteDurationMs;
        }
        else if (wasGrounded || CoyoteTimerMs > 0f)
        {
            CoyoteTimerMs = MathF.Max(0f, CoyoteTimerMs - dtMs);
        }
    }

    public void BufferJump()
    {
        JumpBufferTimerMs = JumpBufferDurationMs;
    }

    public void TryExecuteJump()
    {
        if (JumpBufferTimerMs > 0f && CanCoyoteJump())
        {
            Jump();
        }
    }

    public void Jump()
    {
        Vel.Y = JumpForce;
        IsGrounded = false;
        CoyoteTimerMs = 0f;
        JumpBufferTimerMs = 0f;
    }

    public override void Update(float deltaTime)
    {
        float dtMs = deltaTime * 1000f;
        if (JumpBufferTimerMs > 0f)
            JumpBufferTimerMs = MathF.Max(0f, JumpBufferTimerMs - dtMs);

        Vel.Y += Gravity * deltaTime;
        if (Vel.Y > 25f) Vel.Y = 25f;
    }
}
