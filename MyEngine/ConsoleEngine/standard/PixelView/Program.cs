using System;
using System.Collections.Generic;
using ConsoleEngine;

// 시나리오 한 장면(컷)의 데이터 구조
record ScenarioCut(string ImageFileName, string Speaker, string Dialogue);

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1. Images 폴더에서 모든 BMP 파일 불러오기
        List<ImageEntry> entries = ImageFolder.Load("Images");

        // 2. 오프닝 시나리오 대본 (Images 폴더 내 실제 파일명으로 수정하세요)
        var script = new List<ScenarioCut>
        {
            new ScenarioCut("scene1.bmp", "Narrator", "Long ago, three Light Shards were lost in the forest."),
            new ScenarioCut("scene2.bmp", "Traveler", "I must collect all shards before darkness falls."),
            new ScenarioCut("scene3.bmp", "System",   "Press [Space] or [Enter] to start the game!")
        };

        // 3. 첫 장면으로 ScenarioScene을 설정하여 SceneGame 실행
        var firstScene = new ScenarioScene(entries, script);
        var game = new SceneGame(70, 36, firstScene, framesPerSecond: 20);
        game.Run();
    }
}

// =========================================================================
// [1단계] 오프닝 시나리오 연출 장면 (정지 픽셀 이미지 + 대사창)
// =========================================================================
class ScenarioScene : Scene
{
    private const int ScreenWidth = 70;
    private const int BgLayer = 0;
    private const int ActorLayer = 1;
    private const int UiLayer = 2;

    private readonly Dictionary<string, PixelImage?> _imageMap;
    private readonly List<ScenarioCut> _script;
    private readonly PixelImage _humanSprite;

    private int _cutIndex;

    public ScenarioScene(List<ImageEntry> entries, List<ScenarioCut> script)
    {
        _script = script;
        _imageMap = new Dictionary<string, PixelImage?>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            _imageMap[entry.FileName] = entry.Image;
        }

        // 단일 정지 인간 픽셀 스프라이트 생성
        _humanSprite = SpriteFactory.CreateHumanSprite();
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            QuitGame();
            return;
        }

        if (key == ConsoleKey.Spacebar || key == ConsoleKey.Enter || key == ConsoleKey.RightArrow)
        {
            _cutIndex++;
            // 시나리오가 모두 끝나면 본 게임(GameplayScene)으로 전환
            if (_cutIndex >= _script.Count)
            {
                SwitchToGameplay();
            }
        }
    }

    private void SwitchToGameplay()
    {
        var gameplayScene = new GameplayScene(_humanSprite);
        // Scene 내장 메서드(ChangeScene / ReplaceScene / Push 등) 또는 리플렉션으로 안전하게 씬 전환
        var pushMethod = typeof(Scene).GetMethod("PushScene", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
                      ?? typeof(Scene).GetMethod("ChangeScene", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
                      ?? typeof(Scene).GetMethod("ReplaceScene", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

        if (pushMethod != null)
        {
            pushMethod.Invoke(this, new object[] { gameplayScene });
            return;
        }

        // Scene 클래스에 Manager 프로퍼티가 있는 경우 탐색
        foreach (var prop in typeof(Scene).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public))
        {
            if (prop.PropertyType == typeof(SceneManager))
            {
                var mgr = prop.GetValue(this) as SceneManager;
                //mgr?.Replace(gameplayScene);
                return;
            }
        }
    }

    public override void Update(float deltaTime)
    {
        // 애니메이션 제거됨 (정지 화면 유지)
    }

    public override void Render(Screen screen)
    {
        if (_cutIndex >= _script.Count) return;
        ScenarioCut cut = _script[_cutIndex];

        // 1. 배경 BMP 이미지 그리기 (BgLayer = 0)
        if (_imageMap.TryGetValue(cut.ImageFileName, out PixelImage? bg) && bg != null)
        {
            int left = (ScreenWidth - bg.Width * 2) / 2;
            bg.Draw(screen, left, 1, 0, bg.Height, BgLayer);
        }
        else
        {
            screen.DrawText(2, 2, $"[Image Missing: {cut.ImageFileName}]", ConsoleColor.Red, BgLayer);
        }

        // 2. 정지된 인간 픽셀 이미지 그리기 (ActorLayer = 1)
        _humanSprite.Draw(screen, 8, 21, 0, _humanSprite.Height, ActorLayer);

        // 3. 상단 안내 및 하단 대사창 그리기 (UiLayer = 2)
        screen.DrawText(2, 0, $"STORY {_cutIndex + 1}/{_script.Count}  [Space/Enter: Next | Esc: Quit]", ConsoleColor.Cyan, UiLayer);

        int boxTop = 30;
        string border = "+" + new string('-', ScreenWidth - 4) + "+";
        screen.DrawText(1, boxTop, border, ConsoleColor.White, UiLayer);
        screen.DrawText(1, boxTop + 1, $"| [{cut.Speaker}]".PadRight(ScreenWidth - 3) + "|", ConsoleColor.Green, UiLayer);
        screen.DrawText(1, boxTop + 2, $"| {cut.Dialogue}".PadRight(ScreenWidth - 3) + "|", ConsoleColor.White, UiLayer);
        screen.DrawText(1, boxTop + 3, border, ConsoleColor.White, UiLayer);
    }
}

// =========================================================================
// [2단계] 본 게임 플레이 장면 (World + GameObject + BoxCollider 활용)
// =========================================================================
class GameplayScene : Scene
{
    private const int Width = 70;
    private const int Height = 36;

    private readonly World _world = new World();
    private readonly PlayerController _playerController;
    private readonly GameStatus _status = new GameStatus();

    public GameplayScene(PixelImage humanSprite)
    {
        // 1. 플레이어 오브젝트 생성 (픽셀 이미지 + 충돌 상자 + 이동 컨트롤러)
        var player = new GameObject("Player", 6f, 6f);
        player.AddComponent(new PixelRenderer(humanSprite, layer: 2));
        player.AddComponent(new BoxCollider(humanSprite.Width * 2, humanSprite.Height));
        _playerController = player.AddComponent(new PlayerController());
        _world.Add(player);

        // 2. 외곽 벽 및 장애물 벽 생성 (IsSolid = true -> 충돌 시 이동 취소)
        CreateWall(0, 2, Width, 1);              // 상단 벽
        CreateWall(0, Height - 2, Width, 1);     // 하단 벽
        CreateWall(0, 2, 1, Height - 3);         // 좌측 벽
        CreateWall(Width - 1, 2, 1, Height - 3); // 우측 벽
        CreateWall(26, 8, 2, 14);                // 중앙 장애물 벽 1
        CreateWall(44, 14, 2, 14);               // 중앙 장애물 벽 2

        // 3. 수집 아이템 (빛의 조각 3개) 배치
        CreateShard(18, 26);
        CreateShard(36, 10);
        CreateShard(58, 24);
    }

    private void CreateWall(int x, int y, int w, int h)
    {
        var wall = new GameObject("Wall", x, y);
        wall.AddComponent(new BoxCollider(w, h) { IsSolid = true });
        wall.AddComponent(new RectRenderer(w, h, '#', ConsoleColor.DarkGray, layer: 1));
        _world.Add(wall);
    }

    private void CreateShard(int x, int y)
    {
        var shard = new GameObject("Shard", x, y);
        shard.AddComponent(new BoxCollider(2, 1) { IsSolid = false });
        shard.AddComponent(new ShardItem(_status));
        _world.Add(shard);
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            QuitGame();
            return;
        }
        _playerController.OnKey(key);
    }

    public override void Update(float deltaTime)
    {
        if (!_status.IsCleared)
        {
            _world.Update(deltaTime);
        }
    }

    public override void Render(Screen screen)
    {
        string hud = $"[STAGE 1] Shards: {_status.Collected} / {_status.Total}   (Arrows: Move | Esc: Quit)";
        screen.DrawText(2, 0, hud, ConsoleColor.Yellow, layer: 10);

        _world.Render(screen);

        if (_status.IsCleared)
        {
            int cx = 18;
            int cy = 15;
            screen.DrawText(cx, cy,     "+--------------------------------+", ConsoleColor.Green, 20);
            screen.DrawText(cx, cy + 1, "|   STAGE CLEAR! ALL SHARDS GOT! |", ConsoleColor.White, 20);
            screen.DrawText(cx, cy + 2, "|      Press [Esc] to Exit       |", ConsoleColor.Gray,  20);
            screen.DrawText(cx, cy + 3, "+--------------------------------+", ConsoleColor.Green, 20);
        }
    }
}

// =========================================================================
// 게임 컴포넌트 및 픽셀 스프라이트 팩토리
// =========================================================================
class GameStatus
{
    public int Collected { get; set; }
    public int Total { get; } = 3;
    public bool IsCleared => Collected >= Total;
}

class PlayerController : Component
{
    private float _dx;
    private float _dy;

    public void OnKey(ConsoleKey key)
    {
        if (key == ConsoleKey.LeftArrow)  _dx = -2f;
        if (key == ConsoleKey.RightArrow) _dx = 2f;
        if (key == ConsoleKey.UpArrow)    _dy = -1f;
        if (key == ConsoleKey.DownArrow)  _dy = 1f;
    }

    public override void Update(float deltaTime)
    {
        Owner.X += _dx;
        Owner.Y += _dy;
        _dx = 0f;
        _dy = 0f;
    }
}

class PixelRenderer : Component
{
    private readonly PixelImage _image;
    private readonly int _layer;

    public PixelRenderer(PixelImage image, int layer)
    {
        _image = image;
        _layer = layer;
    }

    public override void Render(Screen screen)
    {
        _image.Draw(screen, (int)MathF.Floor(Owner.X), (int)MathF.Floor(Owner.Y), 0, _image.Height, _layer);
    }
}

class RectRenderer : Component
{
    private readonly int _w;
    private readonly int _h;
    private readonly char _ch;
    private readonly ConsoleColor _color;
    private readonly int _layer;

    public RectRenderer(int w, int h, char ch, ConsoleColor color, int layer)
    {
        _w = w;
        _h = h;
        _ch = ch;
        _color = color;
        _layer = layer;
    }

    public override void Render(Screen screen)
    {
        int sx = (int)MathF.Floor(Owner.X);
        int sy = (int)MathF.Floor(Owner.Y);
        for (int y = 0; y < _h; y++)
            for (int x = 0; x < _w; x++)
                screen.Draw(sx + x, sy + y, _ch, _color, _layer);
    }
}

class ShardItem : Component, ICollisionListener
{
    private readonly GameStatus _status;

    public ShardItem(GameStatus status)
    {
        _status = status;
    }

    public void OnCollision(GameObject other)
    {
        if (other.Name == "Player" && !Owner.IsDestroyed)
        {
            _status.Collected++;
            Owner.Destroy();
        }
    }

    public override void Render(Screen screen)
    {
        int x = (int)MathF.Floor(Owner.X);
        int y = (int)MathF.Floor(Owner.Y);
        screen.DrawText(x, y, "<>", ConsoleColor.Cyan, layer: 1);
    }
}

static class SpriteFactory
{
    // 7x9 픽셀 인간 정지 스프라이트 생성
    public static PixelImage CreateHumanSprite()
    {
        string[] pattern =
        {
            "..HHH..",
            "..HHH..",
            "...S...",
            ".BBBBB.",
            "S.BBB.S",
            "..BBB..",
            "..P.P..",
            "..P.P..",
            ".FF.FF."
        };

        int h = pattern.Length;
        int w = pattern[0].Length;
        var pixels = new Rgb[h, w];

        Rgb hair  = new Rgb(193, 156, 0);
        Rgb skin  = new Rgb(249, 241, 165);
        Rgb body  = new Rgb(59, 120, 255);
        Rgb pants = new Rgb(58, 150, 221);
        Rgb foot  = new Rgb(204, 204, 204);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                pixels[y, x] = pattern[y][x] switch
                {
                    'H' => hair,
                    'S' => skin,
                    'B' => body,
                    'P' => pants,
                    'F' => foot,
                    _   => ConsolePalette.Transparent
                };
            }
        }
        return new PixelImage(pixels);
    }
}
