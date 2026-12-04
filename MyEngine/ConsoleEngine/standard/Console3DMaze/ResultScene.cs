using System;

namespace Console3DMaze
{
    public class ResultScene : Scene
    {
        private float _blinkTimer = 0f;
        private bool _highlight = true;

        public ResultScene(SceneManager manager) : base(manager) { }

        public override void Update(float deltaTime)
        {
            _blinkTimer += deltaTime;
            if (_blinkTimer >= 0.4f)
            {
                _blinkTimer = 0f;
                _highlight = !_highlight;
            }

            // R 키 Release 시 재도전, Enter 키 Release 시 타이틀로 복귀
            if (InputManager.IsReleased(ConsoleKey.R))
            {
                Manager.ChangeScene(SceneType.Game);
            }
            else if (InputManager.IsReleased(ConsoleKey.Enter))
            {
                Manager.ChangeScene(SceneType.Title);
            }
            else if (InputManager.IsPressed(ConsoleKey.Escape))
            {
                Manager.IsRunning = false;
            }
        }

        public override void Render(ConsoleRenderer renderer)
        {
            renderer.Clear(' ', ConsoleColor.White, ConsoleColor.Black);

            int cx = renderer.Width / 2;
            int cy = renderer.Height / 2;

            ConsoleColor bannerColor = _highlight ? ConsoleColor.Green : ConsoleColor.Yellow;

            string banner = "★ CONGRATULATIONS! MAZE ESCAPED! ★";
            string timeStat = $"Clear Time : {Manager.LastClearTime:F2} seconds";
            string keyStat = $"Keys Found : {Manager.LastKeysCollected} / {Manager.TotalKeys}";
            string retry = "Press & Release [R] to Play Again";
            string toTitle = "Press & Release [ENTER] for Title Screen";
            string exit = "Press [ESC] to Quit";

            renderer.DrawText(cx - banner.Length / 2, cy - 5, banner, bannerColor);
            renderer.DrawText(cx - timeStat.Length / 2, cy - 2, timeStat, ConsoleColor.Cyan);
            renderer.DrawText(cx - keyStat.Length / 2, cy, keyStat, ConsoleColor.Yellow);
            renderer.DrawText(cx - retry.Length / 2, cy + 3, retry, ConsoleColor.White);
            renderer.DrawText(cx - toTitle.Length / 2, cy + 5, toTitle, ConsoleColor.Gray);
            renderer.DrawText(cx - exit.Length / 2, cy + 7, exit, ConsoleColor.DarkRed);
        }
    }
}
