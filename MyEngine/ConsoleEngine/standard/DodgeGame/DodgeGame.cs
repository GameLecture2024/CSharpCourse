using ConsoleEngine;

// 게임 v1.0 (태그 game-v1.0.0) — docs/system-plan.md의 규칙 ↔ 구현 대응표를 따른다
class DodgeGame : GameBase
{
    private const int Width = 30;             // 규칙 1: 30×20칸
    private const int Height = 20;
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;    // 최종 목표

    // 차징 공격 관련 상수
    private const float MinChargeTime = 0.3f; // 최소 발사 차징 시간 (0.3초)
    private const float MaxChargeTime = 1.0f; // 풀 차징 시간 (1.0초 - 관통 공격)
    private const float BulletSpeed = 25f;    // 투사체 속도 (초당 25칸)

    // 콘솔 키 반복(Key Repeat) 유예 시간 설정
    private const float InitialHoldGrace = 0.55f; // 처음 누른 후 첫 키 반복이 올 때까지의 유예 시간
    private const float RepeatHoldGrace = 0.15f;  // 연속 입력 중 키를 뗐다고 판정하는 유예 시간

    private readonly List<Rock> _rocks = new List<Rock>();
    private readonly List<Bullet> _bullets = new List<Bullet>();

    private int _playerX = Width / 2;         // 맨 아래 줄 가운데
    private float _spawnTimer;
    private float _time;
    private GameState _state = GameState.Playing;

    private float _chargeTime;                // 현재 차징된 시간
    private bool _isCharging;                 // 차징 중인지 여부
    private float _spaceReleaseTimer;         // 스페이스바 뗌 판정용 타이머

    private bool _heavy;
    private bool _wasd;                       // 조작: 화살표 ↔ A/D

    private class Bullet
    {
        public int X;
        public float Y;
        public bool IsPiercing;

        public Bullet(int x, float y, bool isPiercing)
        {
            X = x;
            Y = y;
            IsPiercing = isPiercing;
        }
    }

    public DodgeGame() : base(Width, Height)
    {
        ShowStats = true;
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));   // v0.4.0
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    /// <summary>MoveCommand가 부른다. 진행 중일 때만, 화면 안에서만 움직인다.</summary>
    public void MovePlayer(int dx)
    {
        if (_state != GameState.Playing) return;
        int x = _playerX + dx;
        if (x >= 0 && x < Width) _playerX = x;          // 규칙 2
    }

    protected override void Input(ConsoleKey key)    // 묶이지 않은 키만 온다
    {
        if (key == ConsoleKey.Escape) Quit();            // 규칙 6
        if (key == ConsoleKey.K) SwapControls();
        if (key == ConsoleKey.H) _heavy = !_heavy;
    }

    private void SwapControls()
    {
        if (_wasd)
        {
            Keys.Rebind(ConsoleKey.A, ConsoleKey.LeftArrow);
            Keys.Rebind(ConsoleKey.D, ConsoleKey.RightArrow);
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D);
        }
        _wasd = !_wasd;
    }

    private void Restart()
    {
        _rocks.Clear();
        _bullets.Clear();
        _playerX = Width / 2;
        _spawnTimer = 0f;
        _time = 0f;
        _chargeTime = 0f;
        _isCharging = false;
        _spaceReleaseTimer = 0f;
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();   // 이번 프레임에 R?
            return;
        }

        if (_heavy) Thread.Sleep(70);         // 프레임마다 70ms 더 걸리게
        if (_state != GameState.Playing) return;

        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            _state = GameState.Clear;
            return;
        }

        // --- 1. 스페이스바 차징 및 발사 로직 (InputState 기반) ---
        if (Keyboard.WasPressed(ConsoleKey.Spacebar))
        {
            if (!_isCharging)
            {
                // 막 누르기 시작한 시점: OS의 초기 키 반복 지연(약 0.5초)을 버틸 수 있도록 유예 시간 부여
                _isCharging = true;
                _spaceReleaseTimer = InitialHoldGrace;
            }
            else
            {
                // 이미 차징 중 연속 입력이 들어오는 상태: 짧은 유예 시간 갱신
                _spaceReleaseTimer = RepeatHoldGrace;
            }
        }

        if (_isCharging)
        {
            _chargeTime = Math.Min(_chargeTime + deltaTime, MaxChargeTime);
            _spaceReleaseTimer -= deltaTime;

            // 유예 시간 내에 추가 스페이스바 입력이 없으면 키를 뗀 것으로 간주
            if (_spaceReleaseTimer <= 0f)
            {
                if (_chargeTime >= MinChargeTime)
                {
                    bool isFullCharge = _chargeTime >= MaxChargeTime;
                    _bullets.Add(new Bullet(_playerX, Height - 2, isFullCharge));
                }
                _isCharging = false;
                _chargeTime = 0f;
            }
        }

        // --- 2. 투사체 이동 및 돌 파괴 판정 ---
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            Bullet b = _bullets[i];
            b.Y -= BulletSpeed * deltaTime;

            if (b.Y < 0)
            {
                _bullets.RemoveAt(i);
                continue;
            }

            for (int j = _rocks.Count - 1; j >= 0; j--)
            {
                Rock rock = _rocks[j];
                if (rock.X == b.X && Math.Abs(rock.Y - b.Y) < 1.0f)
                {
                    _rocks.RemoveAt(j);

                    if (!b.IsPiercing)
                    {
                        _bullets.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // --- 3. 돌 생성 및 이동 ---
        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width)));
            _spawnTimer = SpawnInterval;
        }

        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * deltaTime;             // 초당 10칸
            if ((int)rock.Y == Height - 1 && rock.X == _playerX)
                _state = GameState.GameOver;              // 규칙 4
            if (rock.Y >= Height) _rocks.RemoveAt(i);
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');

        foreach (Bullet b in _bullets)
            screen.Draw(b.X, (int)b.Y, b.IsPiercing ? '‖' : '|');

        char playerChar = '@';
        if (_isCharging)
            playerChar = _chargeTime >= MaxChargeTime ? 'A' : 'a';
        screen.Draw(_playerX, Height - 1, playerChar);

        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, _wasd ? "MOVE A/D (K)" : "MOVE <-/-> (K)");
        screen.DrawText(0, 2, _heavy ? "HEAVY ON (H)" : "H: heavy test");

        int chargeBlocks = (int)((_chargeTime / MaxChargeTime) * 5);
        string gauge = new string('#', chargeBlocks).PadRight(5, '-');
        string chargeStatus = _chargeTime >= MaxChargeTime ? "MAX!" : "SPACE";
        screen.DrawText(15, 0, $"[{gauge}] {chargeStatus}");

        if (_state == GameState.GameOver)
            screen.DrawText(5, 9, "GAME OVER - R: retry");
        if (_state == GameState.Clear)
            screen.DrawText(6, 9, "CLEAR! - R: retry");
    }
}
