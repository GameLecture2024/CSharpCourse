using ConsoleEngine;

// 플레이: 협동 실습 피하기 게임의 규칙 그대로. 끝나면 결과 장면으로 바꾼다
class PlayScene : Scene
{
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;    // 최종 목표

    private readonly List<Rock> _rocks = new List<Rock>();
    private int _playerX = Arena.Width / 2;
    private float _spawnTimer;
    private float _time;

    public PlayScene()
    {
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    public void MovePlayer(int dx)
    {
        int x = _playerX + dx;
        if (x >= 0 && x < Arena.Width) _playerX = x;     // 규칙 2
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.P) PushScene(new PauseScene());     // 위에 겹친다
        if (key == ConsoleKey.S) PushScene(new ShopScene());      // 상점 열기
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            ChangeTo(new ResultScene(true, _time));
            return;
        }
        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Arena.Width)));
            _spawnTimer = SpawnInterval;
        }
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * deltaTime;
            if ((int)rock.Y == Arena.Height - 1 && rock.X == _playerX)
                ChangeTo(new ResultScene(false, _time));  // 규칙 4
            if (rock.Y >= Arena.Height) _rocks.RemoveAt(i);
        }
    }

    public override void Render(Screen screen)
    {
        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');
        screen.Draw(_playerX, Arena.Height - 1, '@');
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, "P: pause  S: shop");
    }
}
