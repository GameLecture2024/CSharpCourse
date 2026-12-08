using ConsoleEngine;

// 탐험 — 엔진 v0.11.0: 화면(30×20)보다 큰 지도(60×24)를 카메라가 따라간다. $를 모아 E로 나간다
class ExploreScene : Scene
{
    private static readonly string[] Level =
    {
        "############################################################",
        "#S    #        $      #                 #           $      #",
        "#     #   ######      #     $     ####  #   #####          #",
        "#  $  #        #      #           #  #  #       #    ###   #",
        "#     ######   #   ####   #####   #  #      $   #      #   #",
        "#              #          #   #   #  ########   ####   #   #",
        "####   ####    #####      # $ #   #                    #   #",
        "#      #  #        #      #   #   #####   ######   $   #   #",
        "#  $   #  #   $    #          #       #   #    #       #   #",
        "#      #  ######   ########   #####   #   #  $ #   #####   #",
        "#      #                          #   #   #    #           #",
          "#####  #   ####################   #   #   ##  ##   ######  #",
    "#      #   #                  #       #            #    #  #",
    "#   ####   #   $    ######    #####   ######       #  $ #  #",
    "#          #        #    #        #        #   #####    #  #",
    "#   $      #####    # $  #   $    #   $    #            #  #",
    "#####          #    #    #        #####    #####   ######  #",
    "#     ######   #    ##  ##                     #           #",
    "#  $       #   #                ########       #   $       #",
    "#          #   ######   $       #      #   #####           #",
    "######     #                    #  $   #           #########",
    "#          ##########   #####   #      #   ####            #",
    "#   $                       #          #      #          E #",
    "############################################################",
};
    private readonly TileMap _map = new TileMap(Level);
    private readonly GameObject _player;
    private int _coins;
    private float _time;

    public ExploreScene()
    {
        GameObject level = World.Add(new GameObject("map"));
        var renderer = level.AddComponent(new TileMapRenderer(_map));
        renderer.Colors['#'] = ConsoleColor.DarkGray;
        renderer.Colors['$'] = ConsoleColor.Yellow;
        renderer.Colors['E'] = ConsoleColor.Green;
        renderer.Colors['S'] = ConsoleColor.DarkGray;

        (int startX, int startY) = _map.Find('S');
        _player = World.Add(new GameObject("player", startX, startY));
        _player.AddComponent(new CharRenderer('@', ConsoleColor.Cyan, 2));

        Camera = new Camera(Arena.Width, Arena.Height);
        Keys.Bind(ConsoleKey.LeftArrow, new StepCommand(this, -1, 0));
        Keys.Bind(ConsoleKey.RightArrow, new StepCommand(this, +1, 0));
        Keys.Bind(ConsoleKey.UpArrow, new StepCommand(this, 0, -1));
        Keys.Bind(ConsoleKey.DownArrow, new StepCommand(this, 0, +1));
    }
    /// <summary>StepCommand가 부른다. 벽이면 움직이지 않는다.</summary>
    public void Step(int dx, int dy)
    {
        int x = (int)_player.X + dx;
        int y = (int)_player.Y + dy;
        if (_map.IsSolid(x, y)) return;
        _player.X = x;
        _player.Y = y;
        char tile = _map.GetTile(x, y);
        if (tile == '$')
        {
            _coins++;
            _map.SetTile(x, y, ' ');                           // 주운 동전은 지도에서 지운다
        }
        if (tile == 'E') ChangeTo(new ResultScene(true, _time, new ExploreScene()));
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        Camera?.Follow(_player.X, _player.Y);
        Camera?.ClampTo(_map.Width, _map.Height);              // 지도 밖은 보이지 않게
    }

    public override void Render(Screen screen)                 // 화면 좌표: 카메라와 무관
    {
        screen.DrawText(0, 0, $" COIN {_coins}  TIME {(int)_time} ", ConsoleColor.White, 10);
        screen.DrawText(0, Arena.Height - 1, $" @ {(int)_player.X},{(int)_player.Y} ", ConsoleColor.DarkGray, 10);
    }
}

// 한 칸 걷기 명령 (v0.11.0 데모)
class StepCommand : ICommand
{
    private readonly ExploreScene _scene;
    private readonly int _dx;
    private readonly int _dy;

    public StepCommand(ExploreScene scene, int dx, int dy)
    {
        _scene = scene;
        _dx = dx;
        _dy = dy;
    }

    public void Execute()
    {
        _scene.Step(_dx, _dy);
    }
}