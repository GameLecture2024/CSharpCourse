using System;
using System.Collections.Generic;

namespace Console3DMaze
{
    public class GameScene : Scene
    {
        private readonly string[] _map =
        {
            "################",
            "#P.....#.......#",
            "#.###..#.#####.#",
            "#.#K...#.....#.#",
            "#.#.####.###.#.#",
            "#........#...#.#",
            "#####.####.###.#",
            "#.....#....#K..#",
            "#.#####.##.###.#",
            "#.......#......#",
            "#.#####.######.#",
            "#.#...#......#.#",
            "#.#.#.######.#.#",
            "#...#......#..E#",
            "################"
        };

        private readonly List<GameObject> _gameObjects = new();
        private PlayerObject _player = null!;
        private ExitPortalObject _exitPortal = null!;
        private float _elapsedTime = 0f;
        private string _lastInputDebug = "None";

        // 콘솔 색상 테마 (숫자/스페이스 키로 변경 가능)
        private int _themeIndex = 0;
        private readonly (ConsoleColor WallNear, ConsoleColor WallMid, ConsoleColor WallFar, ConsoleColor Floor, ConsoleColor Ceiling)[] _themes =
        {
            (ConsoleColor.White, ConsoleColor.Gray, ConsoleColor.DarkGray, ConsoleColor.DarkGreen, ConsoleColor.DarkBlue),
            (ConsoleColor.Yellow, ConsoleColor.DarkYellow, ConsoleColor.DarkRed, ConsoleColor.DarkGray, ConsoleColor.Black),
            (ConsoleColor.Cyan, ConsoleColor.Blue, ConsoleColor.DarkBlue, ConsoleColor.DarkMagenta, ConsoleColor.Black)
        };

        public GameScene(SceneManager manager) : base(manager) { }

        public override void Enter()
        {
            _gameObjects.Clear();
            int totalKeys = 0;

            for (int y = 0; y < _map.Length; y++)
            {
                for (int x = 0; x < _map[y].Length; x++)
                {
                    char cell = _map[y][x];
                    if (cell == '#')
                    {
                        _gameObjects.Add(new WallObject(x, y));
                    }
                    else if (cell == 'P')
                    {
                        _player = new PlayerObject(x + 0.5f, y + 0.5f, 0f);
                        _gameObjects.Add(_player);
                    }
                    else if (cell == 'K')
                    {
                        _gameObjects.Add(new KeyItemObject(x + 0.5f, y + 0.5f));
                        totalKeys++;
                    }
                    else if (cell == 'E')
                    {
                        _exitPortal = new ExitPortalObject(x + 0.5f, y + 0.5f);
                        _gameObjects.Add(_exitPortal);
                    }
                }
            }

            Manager.TotalKeys = totalKeys;
        }

        public override void Update(float deltaTime)
        {
            _elapsedTime += deltaTime;

            // InputState 상태 확인 및 디버그 표시
            if (InputManager.IsPressed(ConsoleKey.Spacebar))
            {
                _themeIndex = (_themeIndex + 1) % _themes.Length;
                _lastInputDebug = "SPACE: Pressed (Theme Changed)";
            }
            else if (InputManager.IsReleased(ConsoleKey.Spacebar))
            {
                _lastInputDebug = "SPACE: Released";
            }

            if (InputManager.IsPressed(ConsoleKey.Escape))
            {
                Manager.ChangeScene(SceneType.Title);
                return;
            }

            // 회전 (Held 상태)
            if (InputManager.IsHeld(ConsoleKey.A) || InputManager.IsHeld(ConsoleKey.LeftArrow))
            {
                _player.Angle -= _player.RotSpeed * deltaTime;
                _lastInputDebug = "Rotate Left: Held";
            }
            if (InputManager.IsHeld(ConsoleKey.D) || InputManager.IsHeld(ConsoleKey.RightArrow))
            {
                _player.Angle += _player.RotSpeed * deltaTime;
                _lastInputDebug = "Rotate Right: Held";
            }

            // 이동 (Held 상태 + 축 분리 AABB 게임오브젝트 충돌 처리)
            float moveStep = 0f;
            if (InputManager.IsHeld(ConsoleKey.W) || InputManager.IsHeld(ConsoleKey.UpArrow))
            {
                moveStep += _player.MoveSpeed * deltaTime;
                _lastInputDebug = "Move Forward: Held";
            }
            if (InputManager.IsHeld(ConsoleKey.S) || InputManager.IsHeld(ConsoleKey.DownArrow))
            {
                moveStep -= _player.MoveSpeed * deltaTime;
                _lastInputDebug = "Move Backward: Held";
            }

            if (MathF.Abs(moveStep) > 0.0001f)
            {
                float dx = MathF.Cos(_player.Angle) * moveStep;
                float dy = MathF.Sin(_player.Angle) * moveStep;

                MoveWithCollision(dx, 0f);
                MoveWithCollision(0f, dy);
            }

            // 모든 게임 오브젝트 업데이트 및 트리거 충돌 검사
            foreach (var obj in _gameObjects)
            {
                obj.Update(deltaTime);
                if (obj != _player && _player.CheckCollision(obj))
                {
                    _player.OnCollision(obj);
                    obj.OnCollision(_player);
                }
            }

            // 출구 도착 시 결과창 씬으로 이동
            if (_exitPortal != null && _exitPortal.IsEscaped)
            {
                Manager.LastClearTime = _elapsedTime;
                Manager.LastKeysCollected = _player.KeysCollected;
                Manager.ChangeScene(SceneType.Result);
            }
        }

        private void MoveWithCollision(float dx, float dy)
        {
            float prevX = _player.X;
            float prevY = _player.Y;

            _player.X += dx;
            _player.Y += dy;

            foreach (var obj in _gameObjects)
            {
                if (obj.IsSolid && _player.CheckCollision(obj))
                {
                    _player.X = prevX;
                    _player.Y = prevY;
                    break;
                }
            }
        }

        public override void Render(ConsoleRenderer renderer)
        {
            int width = renderer.Width;
            int height = renderer.Height;
            float fov = MathF.PI / 3.0f; // 60도 시야각
            float maxDepth = 16.0f;
            var theme = _themes[_themeIndex];

            // 1. Raycasting + Depth Buffer 기록
            for (int x = 0; x < width; x++)
            {
                float rayAngle = (_player.Angle - fov / 2.0f) + ((float)x / width) * fov;
                float rayDirX = MathF.Cos(rayAngle);
                float rayDirY = MathF.Sin(rayAngle);

                float distanceToWall = 0f;
                bool hitWall = false;
                bool isBoundary = false;

                while (!hitWall && distanceToWall < maxDepth)
                {
                    distanceToWall += 0.05f;
                    int testX = (int)(_player.X + rayDirX * distanceToWall);
                    int testY = (int)(_player.Y + rayDirY * distanceToWall);

                    if (testX < 0 || testX >= _map[0].Length || testY < 0 || testY >= _map.Length)
                    {
                        hitWall = true;
                        distanceToWall = maxDepth;
                    }
                    else if (_map[testY][testX] == '#')
                    {
                        hitWall = true;

                        // 블록 모서리 경계선 판별로 입체감 강화
                        var corners = new List<(float dist, float dot)>();
                        for (int tx = 0; tx < 2; tx++)
                        {
                            for (int ty = 0; ty < 2; ty++)
                            {
                                float vx = testX + tx - _player.X;
                                float vy = testY + ty - _player.Y;
                                float d = MathF.Sqrt(vx * vx + vy * vy);
                                float dot = (rayDirX * vx / d) + (rayDirY * vy / d);
                                corners.Add((d, dot));
                            }
                        }
                        corners.Sort((a, b) => a.dist.CompareTo(b.dist));
                        float boundThreshold = 0.008f;
                        if (MathF.Acos(Math.Clamp(corners[0].dot, -1f, 1f)) < boundThreshold ||
                            MathF.Acos(Math.Clamp(corners[1].dot, -1f, 1f)) < boundThreshold)
                        {
                            isBoundary = true;
                        }
                    }
                }

                // 어안 렌즈 왜곡 보정 후 DepthBuffer 저장
                float correctedDepth = distanceToWall * MathF.Cos(rayAngle - _player.Angle);
                renderer.DepthBuffer[x] = correctedDepth;

                int ceiling = (int)(height / 2.0f - height / correctedDepth);
                int floor = height - ceiling;

                char wallShade;
                ConsoleColor wallColor;

                if (isBoundary)
                {
                    wallShade = '|';
                    wallColor = ConsoleColor.Black;
                }
                else if (correctedDepth <= maxDepth / 4.0f)
                {
                    wallShade = '█'; // █
                    wallColor = theme.WallNear;
                }
                else if (correctedDepth < maxDepth / 2.5f)
                {
                    wallShade = '▓'; // ▓
                    wallColor = theme.WallMid;
                }
                else if (correctedDepth < maxDepth / 1.5f)
                {
                    wallShade = '▒'; // ▒
                    wallColor = theme.WallFar;
                }
                else if (correctedDepth < maxDepth)
                {
                    wallShade = '░'; // ░
                    wallColor = ConsoleColor.DarkGray;
                }
                else
                {
                    wallShade = ' ';
                    wallColor = ConsoleColor.Black;
                }

                for (int y = 0; y < height; y++)
                {
                    if (y <= ceiling)
                    {
                        renderer.SetPixel(x, y, ' ', ConsoleColor.Black, theme.Ceiling);
                    }
                    else if (y > ceiling && y <= floor)
                    {
                        renderer.SetPixel(x, y, wallShade, wallColor, ConsoleColor.Black);
                    }
                    else
                    {
                        float floorRatio = 1.0f - ((y - height / 2.0f) / (height / 2.0f));
                        char floorChar = floorRatio < 0.35f ? '#' : (floorRatio < 0.65f ? '=' : '.');
                        renderer.SetPixel(x, y, floorChar, theme.Floor, ConsoleColor.Black);
                    }
                }
            }

            // 2. Depth Buffer를 활용한 3D 빌보드 스프라이트(열쇠, 출구) 렌더링
            RenderSprites(renderer, fov, maxDepth);

            // 3. 상단 HUD & 우측 상단 미니맵 렌더링
            RenderHUD(renderer);
        }

        private void RenderSprites(ConsoleRenderer renderer, float fov, float maxDepth)
        {
            var sprites = new List<(GameObject obj, float dist)>();
            foreach (var obj in _gameObjects)
            {
                if (!obj.IsActive || obj is WallObject || obj is PlayerObject) continue;
                float dx = obj.X - _player.X;
                float dy = obj.Y - _player.Y;
                float dist = MathF.Sqrt(dx * dx + dy * dy);
                sprites.Add((obj, dist));
            }

            // 먼 오브젝트부터 정렬 (Painter's Algorithm)
            sprites.Sort((a, b) => b.dist.CompareTo(a.dist));

            foreach (var (obj, dist) in sprites)
            {
                if (dist < 0.3f || dist >= maxDepth) continue;

                float dx = obj.X - _player.X;
                float dy = obj.Y - _player.Y;
                float angleToSprite = MathF.Atan2(dy, dx) - _player.Angle;

                while (angleToSprite < -MathF.PI) angleToSprite += 2f * MathF.PI;
                while (angleToSprite > MathF.PI) angleToSprite -= 2f * MathF.PI;

                if (MathF.Abs(angleToSprite) < fov * 0.6f)
                {
                    int spriteCeiling = (int)(renderer.Height / 2.0f - renderer.Height / dist);
                    int spriteFloor = renderer.Height - spriteCeiling;
                    int spriteHeight = Math.Max(1, spriteFloor - spriteCeiling);
                    int spriteWidth = spriteHeight; // 정사각 비율 보정

                    float screenXCenter = (0.5f * (angleToSprite / (fov / 2.0f)) + 0.5f) * renderer.Width;

                    for (int sx = 0; sx < spriteWidth; sx++)
                    {
                        int column = (int)(screenXCenter + sx - spriteWidth / 2.0f);
                        if (column < 0 || column >= renderer.Width) continue;

                        // 핵심: DepthBuffer보다 가까이 있을 때만 픽셀을 그림 (벽 뒤에 가려짐 처리)
                        if (dist < renderer.DepthBuffer[column])
                        {
                            for (int sy = 0; sy < spriteHeight; sy++)
                            {
                                int row = spriteCeiling + sy;
                                if (row >= 0 && row < renderer.Height)
                                {
                                    renderer.SetPixel(column, row, obj.SpriteChar, obj.Color, ConsoleColor.Black);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void RenderHUD(ConsoleRenderer renderer)
        {
            string info = $" TIME: {_elapsedTime:F1}s | KEYS: {_player.KeysCollected}/{Manager.TotalKeys} | [SPACE] Color | [ESC] Title ";
            renderer.DrawText(0, 0, info, ConsoleColor.Black, ConsoleColor.Yellow);
            renderer.DrawText(0, 1, $" InputState: {_lastInputDebug} ", ConsoleColor.White, ConsoleColor.DarkGray);

            // 미니맵 출력
            int mapOffsetX = renderer.Width - _map[0].Length - 2;
            int mapOffsetY = 2;
            for (int y = 0; y < _map.Length; y++)
            {
                for (int x = 0; x < _map[y].Length; x++)
                {
                    char c = _map[y][x];
                    ConsoleColor fg = c == '#' ? ConsoleColor.Gray : ConsoleColor.DarkGray;
                    if (c == 'E') fg = ConsoleColor.Cyan;
                    renderer.SetPixel(mapOffsetX + x, mapOffsetY + y, c == '#' ? '#' : '.', fg, ConsoleColor.Black);
                }
            }

            // 활성 아이템 및 플레이어 미니맵 표시
            foreach (var obj in _gameObjects)
            {
                if (!obj.IsActive) continue;
                int mx = mapOffsetX + (int)obj.X;
                int my = mapOffsetY + (int)obj.Y;
                if (obj is KeyItemObject)
                    renderer.SetPixel(mx, my, 'K', ConsoleColor.Yellow, ConsoleColor.Black);
                else if (obj is ExitPortalObject)
                    renderer.SetPixel(mx, my, 'E', ConsoleColor.Cyan, ConsoleColor.Black);
                else if (obj is PlayerObject)
                    renderer.SetPixel(mx, my, 'P', ConsoleColor.Green, ConsoleColor.Black);
            }
        }
    }
}
