using System;

namespace Console3DMaze
{
    public enum SceneType
    {
        Title,
        Game,
        Result
    }

    public abstract class Scene
    {
        protected SceneManager Manager { get; }

        protected Scene(SceneManager manager)
        {
            Manager = manager;
        }

        public virtual void Enter() { }
        public virtual void Exit() { }
        public abstract void Update(float deltaTime);
        public abstract void Render(ConsoleRenderer renderer);
    }

    public class SceneManager
    {
        private Scene? _currentScene;
        public bool IsRunning { get; set; } = true;
        public float LastClearTime { get; set; }
        public int LastKeysCollected { get; set; }
        public int TotalKeys { get; set; }

        public void ChangeScene(SceneType nextScene)
        {
            _currentScene?.Exit();
            _currentScene = nextScene switch
            {
                SceneType.Title => new TitleScene(this),
                SceneType.Game => new GameScene(this),
                SceneType.Result => new ResultScene(this),
                _ => throw new ArgumentOutOfRangeException(nameof(nextScene))
            };
            _currentScene.Enter();
        }

        public void Update(float deltaTime)
        {
            _currentScene?.Update(deltaTime);
        }

        public void Render(ConsoleRenderer renderer)
        {
            _currentScene?.Render(renderer);
        }
    }
}
