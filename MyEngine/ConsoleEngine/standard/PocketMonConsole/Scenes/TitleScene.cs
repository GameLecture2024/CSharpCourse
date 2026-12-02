using ConsoleEngine;

namespace PocketMonConsole;

public class TitleScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter)
        {
            PlayerData.Reset();
            ChangeTo(new FieldScene());
        }
        else if (key == ConsoleKey.R)
        {
            PushScene(new ResultScene());
        }
        else if (key == ConsoleKey.Escape)
        {
            QuitGame();
        }
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(10, 4, "==================================");
        screen.DrawText(10, 5, "        POCKETMON CONSOLE         ");
        screen.DrawText(10, 6, "==================================");
        screen.DrawText(14, 9, "[ENTER] Start New Game");
        screen.DrawText(14, 11, "[R]     View Battle Records");
        screen.DrawText(14, 13, "[ESC]   Exit");
    }

    public override void Update(float deltaTime) { }

    public override void Exit()
    {
        base.Exit();
    }
}
