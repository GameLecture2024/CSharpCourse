using System;
using System.Diagnostics;
using System.Threading;

namespace Console3DMaze
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = ".NET 9.0 3D Depth Buffer Maze";

            const int screenWidth = 100;
            const int screenHeight = 32;

            ConsoleRenderer renderer = new ConsoleRenderer(screenWidth, screenHeight);
            SceneManager sceneManager = new SceneManager();
            sceneManager.ChangeScene(SceneType.Title);

            Stopwatch stopwatch = Stopwatch.StartNew();
            double previousTime = stopwatch.Elapsed.TotalSeconds;

            while (sceneManager.IsRunning)
            {
                double currentTime = stopwatch.Elapsed.TotalSeconds;
                float deltaTime = (float)(currentTime - previousTime);
                previousTime = currentTime;

                if (deltaTime > 0.1f) deltaTime = 0.1f;

                InputManager.Update();
                sceneManager.Update(deltaTime);
                sceneManager.Render(renderer);
                renderer.Present();

                Thread.Sleep(16); // 약 60 FPS 유지
            }

            Console.ResetColor();
            Console.Clear();
            Console.WriteLine("게임을 종료했습니다.");
        }
    }
}
