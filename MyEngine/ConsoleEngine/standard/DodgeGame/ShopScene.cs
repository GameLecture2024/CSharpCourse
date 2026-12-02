using ConsoleEngine;

// 상점: S 또는 Esc로 닫고 이전 장면으로 복귀
class ShopScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.S || key == ConsoleKey.Escape)
            PopScene();
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(4, 5,  "+--------------------+");
        screen.DrawText(4, 6,  "|        SHOP        |");
        screen.DrawText(4, 7,  "|                    |");
        screen.DrawText(4, 8,  "|  1. Speed Up       |");
        screen.DrawText(4, 9,  "|  2. Shield         |");
        screen.DrawText(4, 10, "|                    |");
        screen.DrawText(4, 11, "|  S / ESC : close   |");
        screen.DrawText(4, 12, "+--------------------+");
    }
}
