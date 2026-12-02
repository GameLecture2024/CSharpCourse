using ConsoleEngine;

namespace PocketMonConsole;

public class ShopScene : Scene
{
    private string _message = "Welcome to PokeMart!";

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.D1)
        {
            if (PlayerData.Gold >= 100)
            {
                PlayerData.Gold -= 100;
                PlayerData.PokeBalls++;
                _message = "Bought 1 PokeBall! (-100G)";
            }
            else _message = "Not enough Gold!";
        }
        else if (key == ConsoleKey.D2)
        {
            if (PlayerData.Gold >= 150)
            {
                PlayerData.Gold -= 150;
                PlayerData.PlayerHp = PlayerData.PlayerMaxHp;
                _message = "Healed to Full HP! (-150G)";
            }
            else _message = "Not enough Gold!";
        }
        else if (key == ConsoleKey.Escape)
        {
            PopScene();
        }
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(4, 2, "====================================");
        screen.DrawText(4, 3, "             POKE MART              ");
        screen.DrawText(4, 4, "====================================");
        screen.DrawText(4, 6, $"Your Gold: {PlayerData.Gold}G | Balls: {PlayerData.PokeBalls} | HP: {PlayerData.PlayerHp}/{PlayerData.PlayerMaxHp}");
        screen.DrawText(4, 8, "[1] Buy PokeBall      - 100G");
        screen.DrawText(4, 9, "[2] Full Heal Potion  - 150G");
        screen.DrawText(4, 11, "[ESC] Exit Shop");
        screen.DrawText(4, 14, $"> {_message}");
    }

    public override void Update(float deltaTime) { }

    public override void Exit()
    {
        base.Exit();
    }
}
