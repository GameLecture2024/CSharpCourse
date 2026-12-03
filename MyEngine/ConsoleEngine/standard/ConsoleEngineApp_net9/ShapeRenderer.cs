namespace ConsoleEngine;

public class ShapeRenderer : Component
{
    private readonly Shape _shape;

    public ShapeRenderer(Shape shape)
    {
        _shape = shape;
    }

    public override void Render(Screen screen)
    {
        int startX = (int)MathF.Floor(Owner.X);
        int startY = (int)MathF.Floor(Owner.Y);

        for (int y = 0; y < _shape.Height; y++)
        {
            for (int x = 0; x < _shape.Width; x++)
            {
                if (_shape.IsFilled(x, y))
                {
                    screen.DrawText(startX + x, startY + y, _shape.GetChar(x, y).ToString());
                }
            }
        }
    }
}
