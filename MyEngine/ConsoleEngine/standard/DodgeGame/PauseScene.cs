using ConsoleEngine;

// 일시정지: 플레이 장면 위에 겹친다. 아래 장면은 갱신되지 않고 그려지기만 한다
class PauseScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.P) PopScene();
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(7, 8, "+--------------+", ConsoleColor.White, 20);
        screen.DrawText(7, 9, "|    PAUSED    |", ConsoleColor.White, 20);
        screen.DrawText(7, 10, "|  P: resume   |", ConsoleColor.White, 20);
        screen.DrawText(7, 11, "+--------------+", ConsoleColor.White, 20);
    }
}