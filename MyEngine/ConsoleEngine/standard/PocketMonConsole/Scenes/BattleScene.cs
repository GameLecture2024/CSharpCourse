using ConsoleEngine;

namespace PocketMonConsole;

public class BattleScene : Scene
{
    private readonly Monster _enemy;
    private string _log = "";
    private bool _battleEnded = false;

    public BattleScene(Monster enemy)
    {
        _enemy = enemy;
        _log = $"Wild {_enemy.Name} appeared!";
    }

    public override void Input(ConsoleKey key)
    {
        if (_battleEnded)
        {
            if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
            {
                if (PlayerData.PlayerHp <= 0)
                    ChangeTo(new TitleScene());
                else
                    PopScene();
            }
            return;
        }

        if (key == ConsoleKey.D1)
        {
            int dmg = Random.Shared.Next(10, 18);
            _enemy.Hp = Math.Max(0, _enemy.Hp - dmg);
            _log = $"You dealt {dmg} dmg to {_enemy.Name}!";

            if (_enemy.Hp == 0)
            {
                int reward = 100;
                PlayerData.Gold += reward;
                PlayerData.Wins++;
                PlayerData.BattleHistory.Add($"[WIN] Defeated {_enemy.Name} (+{reward}G)");
                _log = $"Defeated {_enemy.Name}! Got {reward}G. (Press ENTER)";
                _battleEnded = true;
                return;
            }
            EnemyTurn();
        }
        else if (key == ConsoleKey.D2)
        {
            if (PlayerData.PokeBalls <= 0)
            {
                _log = "No PokeBalls left!";
                return;
            }
            PlayerData.PokeBalls--;

            int catchRate = 40 + (int)((1f - (float)_enemy.Hp / _enemy.MaxHp) * 50);
            if (Random.Shared.Next(100) < catchRate)
            {
                PlayerData.Captures++;
                PlayerData.BattleHistory.Add($"[CAPTURE] Caught {_enemy.Name}!");
                _log = $"Gotcha! {_enemy.Name} was caught! (Press ENTER)";
                _battleEnded = true;
                return;
            }
            _log = $"{_enemy.Name} broke free!";
            EnemyTurn();
        }
        else if (key == ConsoleKey.D3)
        {
            PlayerData.BattleHistory.Add($"[RUN] Escaped from {_enemy.Name}");
            _log = "Got away safely! (Press ENTER)";
            _battleEnded = true;
        }
    }

    private void EnemyTurn()
    {
        PlayerData.PlayerHp = Math.Max(0, PlayerData.PlayerHp - _enemy.Attack);
        _log += $" | {_enemy.Name} hits for {_enemy.Attack}!";

        if (PlayerData.PlayerHp == 0)
        {
            PlayerData.BattleHistory.Add($"[LOSE] Defeated by {_enemy.Name}");
            _log = "You blacked out... (Press ENTER)";
            _battleEnded = true;
        }
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(2, 1, "================ BATTLE ================");
        screen.DrawText(4, 3, $"WILD: {_enemy.Name}   HP: {_enemy.Hp}/{_enemy.MaxHp}");
        screen.DrawText(4, 6, $"YOU : TRAINER       HP: {PlayerData.PlayerHp}/{PlayerData.PlayerMaxHp}");
        screen.DrawText(4, 7, $"PokeBalls: {PlayerData.PokeBalls}");
        screen.DrawText(2, 9, "----------------------------------------");
        screen.DrawText(2, 10, _log);
        screen.DrawText(2, 11, "----------------------------------------");

        if (!_battleEnded)
            screen.DrawText(2, 13, "[1] Attack   [2] Throw Ball   [3] Run");
        else
            screen.DrawText(2, 13, "[ENTER] Continue");
    }

    public override void Update(float deltaTime) { }

    public override void Exit()
    {
        base.Exit();
    }
}
