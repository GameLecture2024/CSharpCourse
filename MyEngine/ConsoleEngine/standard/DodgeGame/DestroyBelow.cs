using ConsoleEngine;

// 화면 아래로 벗어나면 스스로 지우는 컴포넌트 (게임 쪽에서 만든 컴포넌트 예)
class DestroyBelow : Component
{
    private readonly int _bottom;

    public DestroyBelow(int bottom)
    {
        _bottom = bottom;
    }

    public override void Update(float deltaTime)
    {
        if (Owner.Y >= _bottom) Owner.Destroy();
    }
}