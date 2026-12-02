using ConsoleEngine;

namespace PocketMonConsole;

public class ResultScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape || key == ConsoleKey.Enter)
            PopScene();
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(2, 1, "=== SAVED BATTLE RECORDS ===");
        screen.DrawText(2, 3, $"Wins: {PlayerData.Wins} | Captured: {PlayerData.Captures}");
        screen.DrawText(2, 5, "Recent Logs:");

        int startIdx = Math.Max(0, PlayerData.BattleHistory.Count - 10);
        int line = 6;
        for (int i = startIdx; i < PlayerData.BattleHistory.Count; i++)
        {
            screen.DrawText(4, line++, $"- {PlayerData.BattleHistory[i]}");
        }

        if (PlayerData.BattleHistory.Count == 0)
            screen.DrawText(4, 6, "(No battles recorded yet)");

        screen.DrawText(2, 18, "Press ENTER or ESC to return...");
    }

    public override void Update(float deltaTime) { }

    public override void Exit()
    {
        base.Exit();
    }
}
