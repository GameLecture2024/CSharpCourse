using ConsoleEngine;

namespace PocketMonConsole;

public class FieldScene : Scene
{
    // # : 벽, " : 숲(인카운트), S : 상점 입구, . : 일반 길
    private readonly string[] _map =
    {
        "########################################",
        "#....S.................................#",
        "#..........\"\"\"\"\"\"\"\"\"...................#",
        "#..........\"\"\"\"\"\"\"\"\"........\"\"\"\"\"\".....#",
        "#..........\"\"\"\"\"\"\"\"\"........\"\"\"\"\"\".....#",
        "#...........................\"\"\"\"\"\".....#",
        "#......................................#",
        "#....\"\"\"\"\"\"\"\"\"\"\"\"\".....................#",
        "#....\"\"\"\"\"\"\"\"\"\"\"\"\".....................#",
        "#....\"\"\"\"\"\"\"\"\"\"\"\"\".....................#",
        "#......................................#",
        "########################################"
    };

    public override void Input(ConsoleKey key)
    {
        int nx = PlayerData.X;
        int ny = PlayerData.Y;

        if (key == ConsoleKey.UpArrow) ny--;
        else if (key == ConsoleKey.DownArrow) ny++;
        else if (key == ConsoleKey.LeftArrow) nx--;
        else if (key == ConsoleKey.RightArrow) nx++;
        else if (key == ConsoleKey.R) { PushScene(new ResultScene()); return; }
        else if (key == ConsoleKey.Escape) { ChangeTo(new TitleScene()); return; }
        else return;

        if (ny < 0 || ny >= _map.Length || nx < 0 || nx >= _map[0].Length) return;
        char tile = _map[ny][nx];
        if (tile == '#') return;

        PlayerData.X = nx;
        PlayerData.Y = ny;

        // 상점 지점 진입 시 상점 씬 Push
        if (tile == 'S')
        {
            PushScene(new ShopScene());
            return;
        }

        // 숲('"') 타일 이동 시 25% 확률로 랜덤 인카운트 발생
        if (tile == '"' && Random.Shared.Next(100) < 25)
        {
            var template = PlayerData.WildPool[Random.Shared.Next(PlayerData.WildPool.Length)];
            PushScene(new BattleScene(template.Clone()));
        }
    }

    public override void Render(Screen screen)
    {
        for (int y = 0; y < _map.Length; y++)
            screen.DrawText(0, y, _map[y]);

        screen.Draw(PlayerData.X, PlayerData.Y, '@');

        int uiY = _map.Length + 1;
        screen.DrawText(0, uiY, $"HP: {PlayerData.PlayerHp}/{PlayerData.PlayerMaxHp} | Gold: {PlayerData.Gold}G | Balls: {PlayerData.PokeBalls}");
        screen.DrawText(0, uiY + 1, "Controls: Arrows(Move) | R(Records) | ESC(Title)");
        screen.DrawText(0, uiY + 2, "Map: @=You, S=Shop, \"=Tall Grass(Wild Monster)");
    }

    public override void Update(float deltaTime) { }

    public override void Exit()
    {
        base.Exit();
    }
}
