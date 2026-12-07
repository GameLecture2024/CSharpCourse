using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ConsoleActionEngine
{
    #region 1. Win32 API & 더블 버퍼 렌더러 (한글 2칸 및 플리커링 방지)
    public static class NativeMethods
    {
        public const int STD_OUTPUT_HANDLE = -11;
        public const ushort COMMON_LVB_LEADING_BYTE = 0x0100;
        public const ushort COMMON_LVB_TRAILING_BYTE = 0x0200;

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool WriteConsoleOutputW(
            IntPtr hConsoleOutput,
            CHAR_INFO[] lpBuffer,
            COORD dwBufferSize,
            COORD dwBufferCoord,
            ref SMALL_RECT lpWriteRegion);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleScreenBufferSize(IntPtr hConsoleOutput, COORD dwSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleWindowInfo(IntPtr hConsoleOutput, bool bAbsolute, ref SMALL_RECT lpConsoleWindow);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [StructLayout(LayoutKind.Sequential)]
        public struct COORD { public short X; public short Y; public COORD(short x, short y) { X = x; Y = y; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct SMALL_RECT { public short Left; public short Top; public short Right; public short Bottom; }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        public struct CHAR_INFO
        {
            [FieldOffset(0)] public char UnicodeChar;
            [FieldOffset(2)] public ushort Attributes;
        }
    }

    public class ConsoleRenderer
    {
        public readonly int Width;
        public readonly int Height;
        private readonly IntPtr _hConsole;
        private readonly NativeMethods.CHAR_INFO[] _buffer;
        private NativeMethods.SMALL_RECT _rect;

        public ConsoleRenderer(int width, int height)
        {
            Width = width;
            Height = height;
            _hConsole = NativeMethods.GetStdHandle(NativeMethods.STD_OUTPUT_HANDLE);
            _buffer = new NativeMethods.CHAR_INFO[width * height];
            _rect = new NativeMethods.SMALL_RECT { Left = 0, Top = 0, Right = (short)(width - 1), Bottom = (short)(height - 1) };

            Console.CursorVisible = false;
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                Console.SetWindowSize(1, 1);
                NativeMethods.SetConsoleScreenBufferSize(_hConsole, new NativeMethods.COORD((short)width, (short)height));
                NativeMethods.SetConsoleWindowInfo(_hConsole, true, ref _rect);
            }
            catch { }
        }

        public void Clear()
        {
            for (int i = 0; i < _buffer.Length; i++)
            {
                _buffer[i].UnicodeChar = ' ';
                _buffer[i].Attributes = 0x07;
            }
        }

        public static int GetVisualWidth(string str)
        {
            int w = 0;
            foreach (char c in str) w += IsWideChar(c) ? 2 : 1;
            return w;
        }

        public static bool IsWideChar(char c)
        {
            return (c >= 0x1100 && c <= 0x11FF) || (c >= 0x3000 && c <= 0x9FFF) ||
                   (c >= 0xAC00 && c <= 0xD7AF) || (c >= 0xFF01 && c <= 0xFF60);
        }

        public void DrawText(int x, int y, string text, ConsoleColor color = ConsoleColor.White)
        {
            if (y < 0 || y >= Height || string.IsNullOrEmpty(text)) return;
            int curX = x;
            ushort attr = (ushort)color;

            foreach (char c in text)
            {
                bool wide = IsWideChar(c);
                int charWidth = wide ? 2 : 1;

                if (curX >= Width) break;
                if (curX >= 0)
                {
                    int idx = y * Width + curX;
                    if (wide)
                    {
                        if (curX + 1 < Width)
                        {
                            _buffer[idx].UnicodeChar = c;
                            _buffer[idx].Attributes = (ushort)(attr | NativeMethods.COMMON_LVB_LEADING_BYTE);
                            _buffer[idx + 1].UnicodeChar = c;
                            _buffer[idx + 1].Attributes = (ushort)(attr | NativeMethods.COMMON_LVB_TRAILING_BYTE);
                        }
                    }
                    else
                    {
                        _buffer[idx].UnicodeChar = c;
                        _buffer[idx].Attributes = attr;
                    }
                }
                curX += charWidth;
            }
        }

        public void DrawSprite(int x, int y, string[] lines, ConsoleColor color = ConsoleColor.White)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                DrawText(x, y + i, lines[i], color);
            }
        }

        public void Render()
        {
            NativeMethods.WriteConsoleOutputW(
                _hConsole,
                _buffer,
                new NativeMethods.COORD((short)Width, (short)Height),
                new NativeMethods.COORD(0, 0),
                ref _rect);
        }
    }
    #endregion

    #region 2. 입력 시스템 (Down / Hold / Up 구분)
    public enum KeyCode
    {
        Left = 0x25, Up = 0x26, Right = 0x27, Down = 0x28,
        Enter = 0x0D, Space = 0x20, Z = 0x5A, X = 0x58,
        D1 = 0x31, D2 = 0x32, Escape = 0x1B
    }

    public static class Input
    {
        private static readonly Dictionary<KeyCode, bool> _prev = new();
        private static readonly Dictionary<KeyCode, bool> _curr = new();

        static Input()
        {
            foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
            {
                _prev[k] = false;
                _curr[k] = false;
            }
        }

        public static void Update()
        {
            foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
            {
                _prev[k] = _curr[k];
                _curr[k] = (NativeMethods.GetAsyncKeyState((int)k) & 0x8000) != 0;
            }
        }

        public static bool GetKeyDown(KeyCode key) => _curr[key] && !_prev[key];
        public static bool GetKey(KeyCode key) => _curr[key];
        public static bool GetKeyUp(KeyCode key) => !_curr[key] && _prev[key];
    }
    #endregion

    #region 3. 컴포넌트 기반 엔티티, 스프라이트, 애니메이션, 충돌 시스템
    public abstract class Component
    {
        public GameObject Owner { get; set; } = null!;
        public virtual void Update(float dt) { }
        public virtual void Render(ConsoleRenderer renderer) { }
    }

    public class GameObject
    {
        public string Name { get; set; }
        public string Tag { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public bool IsActive { get; set; } = true;
        private readonly List<Component> _components = new();

        public GameObject(string name, string tag = "Default", float x = 0, float y = 0)
        {
            Name = name; Tag = tag; X = x; Y = y;
        }

        public T AddComponent<T>(T comp) where T : Component
        {
            comp.Owner = this;
            _components.Add(comp);
            return comp;
        }

        public T? GetComponent<T>() where T : Component
        {
            foreach (var c in _components) if (c is T t) return t;
            return null;
        }

        public void Update(float dt) { if (IsActive) foreach (var c in _components) c.Update(dt); }
        public void Render(ConsoleRenderer renderer) { if (IsActive) foreach (var c in _components) c.Render(renderer); }
    }

    public class SpriteAnimator : Component
    {
        public ConsoleColor Color { get; set; } = ConsoleColor.White;
        private readonly Dictionary<string, (string[][] frames, float fps)> _clips = new();
        public string CurrentState { get; private set; } = "";
        private int _frameIndex;
        private float _timer;

        public void AddClip(string state, string[][] frames, float fps = 6f)
        {
            _clips[state] = (frames, fps);
            if (string.IsNullOrEmpty(CurrentState)) CurrentState = state;
        }

        public void Play(string state)
        {
            if (CurrentState == state || !_clips.ContainsKey(state)) return;
            CurrentState = state;
            _frameIndex = 0;
            _timer = 0f;
            SyncColliderSize();
        }

        public string[] GetCurrentFrame()
        {
            if (!_clips.ContainsKey(CurrentState)) return Array.Empty<string>();
            return _clips[CurrentState].frames[_frameIndex];
        }

        public void SyncColliderSize()
        {
            var col = Owner?.GetComponent<BoxCollider>();
            var frame = GetCurrentFrame();
            if (col == null || frame.Length == 0) return;

            int maxW = 0;
            foreach (var line in frame)
            {
                int w = ConsoleRenderer.GetVisualWidth(line);
                if (w > maxW) maxW = w;
            }
            col.Width = maxW;
            col.Height = frame.Length;
        }

        public override void Update(float dt)
        {
            if (!_clips.ContainsKey(CurrentState)) return;
            var (frames, fps) = _clips[CurrentState];
            if (frames.Length <= 1) return;

            _timer += dt;
            float interval = 1f / fps;
            if (_timer >= interval)
            {
                _timer -= interval;
                _frameIndex = (_frameIndex + 1) % frames.Length;
                SyncColliderSize();
            }
        }

        public override void Render(ConsoleRenderer renderer)
        {
            var frame = GetCurrentFrame();
            renderer.DrawSprite((int)MathF.Round(Owner.X), (int)MathF.Round(Owner.Y), frame, Color);
        }
    }

    public class BoxCollider : Component
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int OffsetX { get; set; }
        public int OffsetY { get; set; }
        public bool IsTrigger { get; set; }

        public float Left => Owner.X + OffsetX;
        public float Right => Left + Width;
        public float Top => Owner.Y + OffsetY;
        public float Bottom => Top + Height;

        public bool Intersects(BoxCollider other)
        {
            return Left < other.Right && Right > other.Left &&
                   Top < other.Bottom && Bottom > other.Top;
        }
    }
    #endregion

    #region 4. 플레이어 상태 머신 & 전투 시스템 (Stand / Crouch / Crawl / Attack / CombatStance)
    public enum PlayerActionState
    {
        Idle, Walk,
        Attack, CombatStance,
        Crouch_Idle, Crouch_Walk,
        Crawl_Idle, Crawl_Move
    }

    public class PlayerController : Component
    {
        public PlayerActionState State { get; private set; } = PlayerActionState.Idle;
        public int Hp { get; set; } = 100;
        public int MaxHp { get; set; } = 100;
        public int AttackPower { get; set; } = 25;
        public float MoveSpeed { get; set; } = 18f;
        public int Facing { get; private set; } = 1;

        private float _stateTimer;
        private readonly float _groundY;
        private readonly List<GameObject> _worldObjects;
        private bool _hasDealtDamageThisSwing;

        public PlayerController(float groundY, List<GameObject> worldObjects)
        {
            _groundY = groundY;
            _worldObjects = worldObjects;
        }

        public override void Update(float dt)
        {
            var col = Owner.GetComponent<BoxCollider>()!;

            if (State == PlayerActionState.Attack)
            {
                _stateTimer -= dt;
                CheckMeleeHit();
                if (_stateTimer <= 0)
                {
                    ChangeState(PlayerActionState.CombatStance);
                    _stateTimer = 2.5f;
                }
                AlignToGround(col);
                return;
            }

            if ((State == PlayerActionState.Idle || State == PlayerActionState.Walk || State == PlayerActionState.CombatStance)
                && (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space)))
            {
                _hasDealtDamageThisSwing = false;
                ChangeState(PlayerActionState.Attack);
                _stateTimer = 0.25f;
                AlignToGround(col);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Down))
            {
                if (State == PlayerActionState.Idle || State == PlayerActionState.Walk || State == PlayerActionState.CombatStance)
                    ChangeState(PlayerActionState.Crouch_Idle);
                else if (State == PlayerActionState.Crouch_Idle || State == PlayerActionState.Crouch_Walk)
                    ChangeState(PlayerActionState.Crawl_Idle);
            }
            else if (Input.GetKeyDown(KeyCode.Up))
            {
                if (State == PlayerActionState.Crawl_Idle || State == PlayerActionState.Crawl_Move)
                    ChangeState(PlayerActionState.Crouch_Idle);
                else if (State == PlayerActionState.Crouch_Idle || State == PlayerActionState.Crouch_Walk)
                    ChangeState(PlayerActionState.Idle);
            }

            float moveDir = 0f;
            if (Input.GetKey(KeyCode.Left)) { moveDir = -1f; Facing = -1; }
            if (Input.GetKey(KeyCode.Right)) { moveDir = 1f; Facing = 1; }

            switch (State)
            {
                case PlayerActionState.Idle:
                case PlayerActionState.Walk:
                    ChangeState(moveDir != 0 ? PlayerActionState.Walk : PlayerActionState.Idle);
                    MoveHorizontal(moveDir * MoveSpeed * dt, col);
                    break;

                case PlayerActionState.CombatStance:
                    if (moveDir != 0)
                    {
                        ChangeState(PlayerActionState.Walk);
                        MoveHorizontal(moveDir * MoveSpeed * dt, col);
                    }
                    else
                    {
                        _stateTimer -= dt;
                        if (_stateTimer <= 0) ChangeState(PlayerActionState.Idle);
                    }
                    break;

                case PlayerActionState.Crouch_Idle:
                case PlayerActionState.Crouch_Walk:
                    ChangeState(moveDir != 0 ? PlayerActionState.Crouch_Walk : PlayerActionState.Crouch_Idle);
                    MoveHorizontal(moveDir * (MoveSpeed * 0.55f) * dt, col);
                    break;

                case PlayerActionState.Crawl_Idle:
                case PlayerActionState.Crawl_Move:
                    ChangeState(moveDir != 0 ? PlayerActionState.Crawl_Move : PlayerActionState.Crawl_Idle);
                    MoveHorizontal(moveDir * (MoveSpeed * 0.3f) * dt, col);
                    break;
            }

            AlignToGround(col);
        }

        private void ChangeState(PlayerActionState next)
        {
            if (State == next) return;
            State = next;
            Owner.GetComponent<SpriteAnimator>()?.Play(next.ToString());
        }

        private void AlignToGround(BoxCollider col)
        {
            Owner.Y = _groundY - col.Height;
        }

        private void MoveHorizontal(float dx, BoxCollider myCol)
        {
            if (dx == 0) return;
            float prevX = Owner.X;
            Owner.X = Math.Clamp(Owner.X + dx, 2, 76 - myCol.Width);

            foreach (var obj in _worldObjects)
            {
                if (obj == Owner || !obj.IsActive) continue;
                var otherCol = obj.GetComponent<BoxCollider>();
                if (otherCol != null && !otherCol.IsTrigger && myCol.Intersects(otherCol))
                {
                    Owner.X = prevX;
                    break;
                }
            }
        }

        private void CheckMeleeHit()
        {
            if (_hasDealtDamageThisSwing) return;
            var myCol = Owner.GetComponent<BoxCollider>()!;
            float atkLeft = Facing == 1 ? myCol.Right : myCol.Left - 5;
            float atkRight = Facing == 1 ? myCol.Right + 5 : myCol.Left;

            foreach (var obj in _worldObjects)
            {
                if (obj.Tag != "Enemy" || !obj.IsActive) continue;
                var eCol = obj.GetComponent<BoxCollider>();
                var enemy = obj.GetComponent<EnemyAI>();
                if (eCol != null && enemy != null)
                {
                    bool hitX = atkLeft < eCol.Right && atkRight > eCol.Left;
                    bool hitY = myCol.Top < eCol.Bottom && myCol.Bottom > eCol.Top;
                    if (hitX && hitY)
                    {
                        enemy.TakeDamage(AttackPower);
                        _hasDealtDamageThisSwing = true;
                        break;
                    }
                }
            }
        }
    }

    public class EnemyAI : Component
    {
        public int Hp { get; private set; }
        public int MaxHp { get; }
        public int RewardGold { get; }
        private readonly GameObject _player;
        private readonly float _groundY;
        private float _attackCooldown = 1.2f;
        private float _hitFlashTimer;

        public EnemyAI(int hp, int reward, GameObject player, float groundY)
        {
            Hp = MaxHp = hp;
            RewardGold = reward;
            _player = player;
            _groundY = groundY;
        }

        public void TakeDamage(int dmg)
        {
            Hp = Math.Max(0, Hp - dmg);
            _hitFlashTimer = 0.15f;
            if (Hp == 0) Owner.IsActive = false;
        }

        public override void Update(float dt)
        {
            var anim = Owner.GetComponent<SpriteAnimator>()!;
            var col = Owner.GetComponent<BoxCollider>()!;
            var pCol = _player.GetComponent<BoxCollider>()!;
            var pCtrl = _player.GetComponent<PlayerController>()!;

            Owner.Y = _groundY - col.Height;

            if (_hitFlashTimer > 0)
            {
                _hitFlashTimer -= dt;
                anim.Color = ConsoleColor.Red;
            }
            else anim.Color = ConsoleColor.Yellow;

            float dist = _player.X - Owner.X;
            if (MathF.Abs(dist) > col.Width + 1)
            {
                anim.Play("Move");
                Owner.X += MathF.Sign(dist) * 6f * dt;
            }
            else
            {
                anim.Play("Idle");
                _attackCooldown -= dt;
                if (_attackCooldown <= 0)
                {
                    _attackCooldown = 1.4f;
                    if (pCtrl.State != PlayerActionState.Crawl_Idle && pCtrl.State != PlayerActionState.Crawl_Move)
                    {
                        if (col.Intersects(pCol) || MathF.Abs(dist) <= col.Width + 2)
                            pCtrl.Hp = Math.Max(0, pCtrl.Hp - 10);
                    }
                }
            }
        }
    }
    #endregion

    #region 5. 게임 데이터 및 씬 루프 (Title -> Game -> Result -> Shop -> Game)
    public class PlayerProgress
    {
        public int Stage { get; set; } = 1;
        public int Gold { get; set; } = 50;
        public int BonusHp { get; set; } = 0;
        public int BonusAtk { get; set; } = 0;
        public bool LastStageCleared { get; set; }
        public int LastEarnedGold { get; set; }
    }

    public interface IScene
    {
        void Enter();
        IScene? Update(float dt);
        void Render(ConsoleRenderer renderer);
    }

    public class TitleScene : IScene
    {
        private readonly PlayerProgress _progress;
        private float _blinkTimer;
        public TitleScene(PlayerProgress progress) => _progress = progress;

        public void Enter() { }
        public IScene? Update(float dt)
        {
            _blinkTimer += dt;
            if (Input.GetKeyDown(KeyCode.Enter)) return new GameScene(_progress);
            return null;
        }

        public void Render(ConsoleRenderer r)
        {
            r.DrawText(22, 5, "====================================", ConsoleColor.Cyan);
            r.DrawText(24, 7, "전술 자세 2D 콘솔 액션 배틀", ConsoleColor.Yellow);
            r.DrawText(22, 9, "====================================", ConsoleColor.Cyan);

            r.DrawText(34, 11, @"  O  /\", ConsoleColor.Green);
            r.DrawText(34, 12, @" /|\// ", ConsoleColor.Green);
            r.DrawText(34, 13, @" / \   ", ConsoleColor.Green);

            r.DrawText(16, 16, "[조작법] 이동: ← → | 자세 낮추기/높이기: ↓ / ↑ | 공격: Z / Space", ConsoleColor.Gray);
            r.DrawText(16, 17, "[전술팁] 엎드리기(Crawl) 상태에서는 적의 상단 공격을 회피합니다!", ConsoleColor.DarkCyan);

            if ((int)(_blinkTimer * 2) % 2 == 0)
                r.DrawText(27, 20, ">> ENTER 키를 눌러 게임 시작 <<", ConsoleColor.White);
        }
    }

    public class GameScene : IScene
    {
        private readonly PlayerProgress _progress;
        private readonly List<GameObject> _objects = new();
        private GameObject _player = null!;
        private const float GroundY = 20f;

        public GameScene(PlayerProgress progress) => _progress = progress;

        public void Enter()
        {
            _objects.Clear();
            _player = CreatePlayer();
            _objects.Add(_player);

            int enemyCount = Math.Min(3, _progress.Stage);
            for (int i = 0; i < enemyCount; i++)
            {
                _objects.Add(CreateEnemy(52 + i * 9, 50 + _progress.Stage * 20, 30 + _progress.Stage * 15));
            }
        }

        private GameObject CreatePlayer()
        {
            var p = new GameObject("Player", "Player", 10, GroundY - 3);
            var anim = p.AddComponent(new SpriteAnimator { Color = ConsoleColor.Cyan });

            anim.AddClip("Idle", new[] {
                new[] { " O ", "/|\\", "/ \\" },
                new[] { " O ", "/|\\", "/ \\" }
            }, 2f);

            anim.AddClip("Walk", new[] {
                new[] { " O ", "/|\\", "/ >" },
                new[] { " O ", "/|\\", "< \\" }
            }, 8f);

            anim.AddClip("Attack", new[] {
                new[] { " O  __", "/|====", "/ \\   " }
            }, 10f);

            anim.AddClip("CombatStance", new[] {
                new[] { " O /", "/|/ ", "/ \\ " }
            }, 4f);

            anim.AddClip("Crouch_Idle", new[] {
                new[] { " O ", "<|>" }
            }, 2f);

            anim.AddClip("Crouch_Walk", new[] {
                new[] { " O ", "<|\\" },
                new[] { " O ", "/|>" }
            }, 6f);

            anim.AddClip("Crawl_Idle", new[] {
                new[] { "__o>" }
            }, 2f);

            anim.AddClip("Crawl_Move", new[] {
                new[] { "~_o>" },
                new[] { "_~o>" }
            }, 6f);

            p.AddComponent(new BoxCollider());
            anim.SyncColliderSize();

            var ctrl = p.AddComponent(new PlayerController(GroundY, _objects));
            ctrl.MaxHp = 100 + _progress.BonusHp;
            ctrl.Hp = ctrl.MaxHp;
            ctrl.AttackPower = 25 + _progress.BonusAtk;
            return p;
        }

        private GameObject CreateEnemy(float x, int hp, int reward)
        {
            var e = new GameObject("Enemy", "Enemy", x, GroundY - 3);
            var anim = e.AddComponent(new SpriteAnimator { Color = ConsoleColor.Yellow });
            anim.AddClip("Idle", new[] {
                new[] { " [M] ", "/| |\\", " / \\ " }
            }, 2f);
            anim.AddClip("Move", new[] {
                new[] { " [M] ", "\\| |/", " / > " },
                new[] { " [M] ", "/| |\\", " < \\ " }
            }, 5f);

            e.AddComponent(new BoxCollider { IsTrigger = true });
            anim.SyncColliderSize();
            e.AddComponent(new EnemyAI(hp, reward, _player, GroundY));
            return e;
        }

        public IScene? Update(float dt)
        {
            foreach (var obj in _objects) obj.Update(dt);

            var pCtrl = _player.GetComponent<PlayerController>()!;
            if (pCtrl.Hp <= 0)
            {
                _progress.LastStageCleared = false;
                _progress.LastEarnedGold = 0;
                return new ResultScene(_progress);
            }

            bool anyEnemyAlive = false;
            int totalReward = 0;
            foreach (var obj in _objects)
            {
                if (obj.Tag == "Enemy")
                {
                    if (obj.IsActive) anyEnemyAlive = true;
                    else totalReward += obj.GetComponent<EnemyAI>()!.RewardGold;
                }
            }

            if (!anyEnemyAlive)
            {
                _progress.LastStageCleared = true;
                _progress.LastEarnedGold = totalReward;
                _progress.Gold += totalReward;
                _progress.Stage++;
                return new ResultScene(_progress);
            }

            return null;
        }

        public void Render(ConsoleRenderer r)
        {
            var pCtrl = _player.GetComponent<PlayerController>()!;
            var pCol = _player.GetComponent<BoxCollider>()!;

            r.DrawText(2, 1, $"스테이지: {_progress.Stage}  |  보유 골드: {_progress.Gold}G", ConsoleColor.White);
            r.DrawText(2, 2, $"체력(HP): {pCtrl.Hp}/{pCtrl.MaxHp}  |  공격력: {pCtrl.AttackPower}", ConsoleColor.Green);
            r.DrawText(2, 3, $"현재 자세: [{pCtrl.State}] (히트박스 크기: {pCol.Width}x{pCol.Height})", ConsoleColor.Cyan);

            r.DrawText(0, (int)GroundY, new string('=', r.Width), ConsoleColor.DarkGray);
            r.DrawText(0, (int)GroundY + 1, new string('/', r.Width), ConsoleColor.DarkGreen);

            foreach (var obj in _objects)
            {
                if (!obj.IsActive) continue;
                obj.Render(r);
                if (obj.Tag == "Enemy")
                {
                    var ai = obj.GetComponent<EnemyAI>()!;
                    r.DrawText((int)obj.X, (int)obj.Y - 1, $"HP:{ai.Hp}", ConsoleColor.Red);
                }
            }
        }
    }

    public class ResultScene : IScene
    {
        private readonly PlayerProgress _progress;
        public ResultScene(PlayerProgress progress) => _progress = progress;

        public void Enter() { }
        public IScene? Update(float dt)
        {
            if (Input.GetKeyDown(KeyCode.Enter))
            {
                if (!_progress.LastStageCleared)
                {
                    _progress.Stage = 1;
                }
                return new ShopScene(_progress);
            }
            return null;
        }

        public void Render(ConsoleRenderer r)
        {
            r.DrawText(24, 6, "==============================", ConsoleColor.White);
            if (_progress.LastStageCleared)
            {
                r.DrawText(30, 8, "★ 스테이지 클리어! ★", ConsoleColor.Yellow);
                r.DrawText(26, 11, $"획득한 전리품 골드: +{_progress.LastEarnedGold}G", ConsoleColor.Green);
            }
            else
            {
                r.DrawText(31, 8, "작전 실패 (전투 불능)", ConsoleColor.Red);
                r.DrawText(25, 11, "스테이지가 1단계로 초기화됩니다.", ConsoleColor.Gray);
            }

            r.DrawText(26, 13, $"현재 총 보유 골드: {_progress.Gold}G", ConsoleColor.Cyan);
            r.DrawText(24, 15, "==============================", ConsoleColor.White);
            r.DrawText(25, 18, ">> ENTER를 눌러 상점으로 이동 <<", ConsoleColor.White);
        }
    }

    public class ShopScene : IScene
    {
        private readonly PlayerProgress _progress;
        private string _message = "원하는 장비를 번호키(1, 2)로 구매하세요.";

        public ShopScene(PlayerProgress progress) => _progress = progress;

        public void Enter() { }
        public IScene? Update(float dt)
        {
            if (Input.GetKeyDown(KeyCode.D1))
            {
                if (_progress.Gold >= 40)
                {
                    _progress.Gold -= 40;
                    _progress.BonusAtk += 10;
                    _message = "전술 검 강화 완료! (공격력 +10)";
                }
                else _message = "골드가 부족합니다! (필요: 40G)";
            }
            else if (Input.GetKeyDown(KeyCode.D2))
            {
                if (_progress.Gold >= 30)
                {
                    _progress.Gold -= 30;
                    _progress.BonusHp += 30;
                    _message = "방탄복 강화 완료! (최대 체력 +30)";
                }
                else _message = "골드가 부족합니다! (필요: 30G)";
            }
            else if (Input.GetKeyDown(KeyCode.Enter))
            {
                return new GameScene(_progress);
            }
            return null;
        }

        public void Render(ConsoleRenderer r)
        {
            r.DrawText(22, 4, "============= [ 전술 보급 상점 ] =============", ConsoleColor.Yellow);
            r.DrawText(24, 6, $"보유 골드: {_progress.Gold}G   |   다음 스테이지: {_progress.Stage}", ConsoleColor.Cyan);

            r.DrawText(22, 9,  "[1] 공격력 강화 (+10)  - 비용: 40G", ConsoleColor.White);
            r.DrawText(22, 11, "[2] 최대 체력 강화 (+30) - 비용: 30G", ConsoleColor.White);

            r.DrawText(22, 14, $"현재 보너스: 공격력 +{_progress.BonusAtk}, 체력 +{_progress.BonusHp}", ConsoleColor.Green);
            r.DrawText(22, 16, $"안내: {_message}", ConsoleColor.Magenta);

            r.DrawText(22, 19, "==============================================", ConsoleColor.Yellow);
            r.DrawText(24, 21, ">> ENTER를 눌러 다음 전투 출격 <<", ConsoleColor.White);
        }
    }
    #endregion

    #region 6. 메인 엔진 루프 (DeltaTime 계산 및 씬 관리)
    internal class Program
    {
        static void Main(string[] args)
        {
            const int ScreenWidth = 80;
            const int ScreenHeight = 25;

            var renderer = new ConsoleRenderer(ScreenWidth, ScreenHeight);
            var progress = new PlayerProgress();
            IScene currentScene = new TitleScene(progress);
            currentScene.Enter();

            var stopwatch = Stopwatch.StartNew();
            double lastTime = stopwatch.Elapsed.TotalSeconds;

            while (true)
            {
                double now = stopwatch.Elapsed.TotalSeconds;
                float deltaTime = (float)(now - lastTime);
                lastTime = now;

                if (deltaTime > 0.1f) deltaTime = 0.1f;

                Input.Update();
                if (Input.GetKeyDown(KeyCode.Escape)) break;

                IScene? nextScene = currentScene.Update(deltaTime);
                if (nextScene != null)
                {
                    currentScene = nextScene;
                    currentScene.Enter();
                }

                renderer.Clear();
                currentScene.Render(renderer);
                renderer.Render();

                System.Threading.Thread.Sleep(16);
            }
        }
    }
    #endregion
}
