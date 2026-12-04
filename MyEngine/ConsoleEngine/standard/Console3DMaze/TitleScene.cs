using System;

namespace Console3DMaze
{
    public class TitleScene : Scene
    {
        private ConsoleColor _titleColor = ConsoleColor.Cyan;
        private readonly ConsoleColor[] _palette =
        {
            ConsoleColor.Cyan, ConsoleColor.Yellow, ConsoleColor.Green, ConsoleColor.Magenta, ConsoleColor.Red
        };
        private int _colorIndex = 0;

        public TitleScene(SceneManager manager) : base(manager) { }

        public override void Update(float deltaTime)
        {
            // InputState.Pressed : 키를 누른 순간
            if (InputManager.IsPressed(ConsoleKey.Spacebar))
            {
                _colorIndex = (_colorIndex + 1) % _palette.Length;
                _titleColor = _palette[_colorIndex];
            }

            // InputState.Released : Enter 키를 눌렀다 뗄 때 게임 씬으로 이동
            if (InputManager.IsReleased(ConsoleKey.Enter))
            {
                Manager.ChangeScene(SceneType.Game);
            }

            if (InputManager.IsPressed(ConsoleKey.Escape))
            {
                Manager.IsRunning = false;
            }
        }

        public override void Render(ConsoleRenderer renderer)
        {
            renderer.Clear(' ', ConsoleColor.White, ConsoleColor.Black);

            int cx = renderer.Width / 2;
            int cy = renderer.Height / 2;

            string title = "=== 3D DEPTH BUFFER MAZE ESCAPE ===";
            string sub = "[ .NET 9.0 Console 3D Raycaster ]";
            string guide1 = "Press & Release [ENTER] to Start Game";
            string guide2 = "Press [SPACE] to Change Theme Color";
            string guide3 = "Press [ESC] to Exit";
            string controls = "In-Game: [W/S] Move | [A/D or Left/Right] Rotate";

            renderer.DrawText(cx - title.Length / 2, cy - 5, title, _titleColor);
            renderer.DrawText(cx - sub.Length / 2, cy - 3, sub, ConsoleColor.DarkGray);
            renderer.DrawText(cx - guide1.Length / 2, cy, guide1, ConsoleColor.Yellow);
            renderer.DrawText(cx - guide2.Length / 2, cy + 2, guide2, _titleColor);
            renderer.DrawText(cx - guide3.Length / 2, cy + 4, guide3, ConsoleColor.Red);
            renderer.DrawText(cx - controls.Length / 2, cy + 7, controls, ConsoleColor.Gray);
        }
    }
}
