using ConsoleEngine;

// 플레이: 협동 실습 피하기 게임의 규칙 그대로. 끝나면 결과 장면으로 바꾼다
class PlayScene : Scene
{
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;    // 최종 목표

    private readonly List<Rock> _rocks = new List<Rock>();
    private int _playerX = Arena.Width / 2;

    private readonly GameObject _player;
    private readonly Pool<GameObject> _rockPool = new Pool<GameObject>();
    private int _created;                     // new로 만든 돌의 수
    private float _spawnTimer;
    private float _time;



    private GameObject CreateRock()
    {
        _created++;
        var rock = new GameObject("rock");
        rock.AddComponent(new CharRenderer('*', ConsoleColor.Yellow, 1));
        rock.AddComponent(new Mover(0f, RockSpeed));
        rock.AddComponent(new DestroyBelow(Arena.Height));
        rock.AddComponent(new BoxCollider());
        rock.AddComponent(new RockHit());
        rock.AddComponent(new ReturnToPool(_rockPool));      // 빠질 때 풀로
        return rock;
    }

    public PlayScene()
    {
        _player = World.Add(new GameObject("player", Arena.Width / 2, Arena.Height - 1));
        _player.AddComponent(new CharRenderer('@', ConsoleColor.Cyan, 2));
        _player.AddComponent(new BoxCollider());
        _player.AddComponent(new PlayerHit(this));
        AddPillar(6);                                     // 새 규칙: 기둥 두 개
        AddPillar(23);
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    private void AddPillar(int x)
    {
        GameObject wall = World.Add(new GameObject("wall", x, Arena.Height - 1));
        wall.AddComponent(new CharRenderer('#', ConsoleColor.DarkGray, 1));
        wall.AddComponent(new BoxCollider { IsSolid = true });
    }

    public void MovePlayer(int dx)
    {
        float x = _player.X + dx;
        if (x >= 0 && x < Arena.Width) _player.X = x;    // 기둥은 World가 막는다
    }

    public void GameOver()
    {
        ChangeTo(new ResultScene(false, _time));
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
            SpawnRock(Random.Shared.Next(Arena.Width));
            _spawnTimer = SpawnInterval;
        }
        foreach (GameObject obj in World)                // 충돌은 아직 직접 (v0.7.0에서 바뀐다)
        {
            if (obj.Name == "rock" && (int)obj.Y == (int)_player.Y && (int)obj.X == (int)_player.X)
                ChangeTo(new ResultScene(false, _time));  // 규칙 4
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

    private void SpawnRock(int x)
    {
        GameObject rock = _rockPool.Get() ?? CreateRock();   // 쉬는 돌이 없을 때만 new
        rock.Revive(x, 0);
        World.Add(rock);
    }

    public override void Render(Screen screen)            // 오브젝트는 World가 이미 그렸다
    {
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, $"P: pause  OBJ {World.Count}");
        screen.DrawText(0, 2, $"NEW {_created} REUSE {_rockPool.ReuseCount}");
    }
}
