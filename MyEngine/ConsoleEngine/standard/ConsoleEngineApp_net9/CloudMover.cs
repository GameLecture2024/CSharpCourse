namespace ConsoleEngine;

public class CloudMover : Component
{
    private readonly float _speed;
    private readonly int _screenWidth;
    private readonly int _shapeWidth;

    public CloudMover(float speed, int screenWidth, int shapeWidth)
    {
        _speed = speed;
        _screenWidth = screenWidth;
        _shapeWidth = shapeWidth;
    }

    public override void Update(float deltaTime)
    {
        Owner.X += _speed * deltaTime;
        if (Owner.X > _screenWidth)
        {
            Owner.X = -_shapeWidth;
        }
    }
}
