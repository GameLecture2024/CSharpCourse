namespace ConsoleEngine;

internal class Program
{
    static void Main(string[] args)
    {
        int width = 80;
        int height = 24;

        var firstScene = new LandscapeScene(width, height);
        var game = new SceneGame(width, height, firstScene, framesPerSecond: 20)
        {
            ShowStats = true
        };

        game.Run();
    }
}
