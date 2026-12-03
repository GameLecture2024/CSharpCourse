namespace ConsoleEngine;

public class LandscapeScene : Scene
{
    private readonly int _width;
    private readonly int _height;
    private readonly World _world = new World();

    public LandscapeScene(int width, int height)
    {
        _width = width;
        _height = height;
        BuildScene();
    }

    private void BuildScene()
    {
        var sun = new GameObject("Sun", _width - 14, 1);
        sun.AddComponent(new ShapeRenderer(Shapes.Sun));
        _world.Add(sun);

        var cloud1 = new GameObject("Cloud1", 5, 2);
        cloud1.AddComponent(new ShapeRenderer(Shapes.Cloud));
        cloud1.AddComponent(new CloudMover(3.5f, _width, Shapes.Cloud.Width));
        _world.Add(cloud1);

        var cloud2 = new GameObject("Cloud2", 35, 4);
        cloud2.AddComponent(new ShapeRenderer(Shapes.Cloud));
        cloud2.AddComponent(new CloudMover(2.0f, _width, Shapes.Cloud.Width));
        _world.Add(cloud2);

        int groundY = _height - 2;

        var mountain = new GameObject("Mountain", 8, groundY - Shapes.Mountain.Height);
        mountain.AddComponent(new ShapeRenderer(Shapes.Mountain));
        _world.Add(mountain);

        var cabin = new GameObject("Cabin", 34, groundY - Shapes.Cabin.Height);
        cabin.AddComponent(new ShapeRenderer(Shapes.Cabin));
        _world.Add(cabin);

        var tree1 = new GameObject("Tree1", 27, groundY - Shapes.PineTree.Height);
        tree1.AddComponent(new ShapeRenderer(Shapes.PineTree));
        _world.Add(tree1);

        var tree2 = new GameObject("Tree2", 52, groundY - Shapes.PineTree.Height);
        tree2.AddComponent(new ShapeRenderer(Shapes.PineTree));
        _world.Add(tree2);

        var ground = new GameObject("Ground", 0, groundY);
        ground.AddComponent(new ShapeRenderer(Shapes.CreateGround(_width)));
        _world.Add(ground);
    }

    public override void Update(float deltaTime)
    {
        _world.Update(deltaTime);
    }

    public override void Render(Screen screen)
    {
        _world.Render(screen);
        screen.DrawText(1, 0, "[ESC] Quit  |  [C] Static AsciiCanvas Preview");
    }

    //public override void HandleKey(ConsoleKey key)
    //{
    //    if (key == ConsoleKey.Escape)
    //    {
    //        Manager.Pop();
    //    }
    //    else if (key == ConsoleKey.C)
    //    {
    //        ShowStaticAsciiPreview();
    //    }
    //}

    private void ShowStaticAsciiPreview()
    {
        var canvas = new AsciiCanvas(_width, _height);
        int groundY = _height - 2;

        canvas.Draw(Shapes.Sun, _width - 14, 1);
        canvas.Draw(Shapes.Cloud, 10, 2);
        canvas.Draw(Shapes.Mountain, 8, groundY - Shapes.Mountain.Height);
        canvas.Draw(Shapes.Cabin, 34, groundY - Shapes.Cabin.Height);
        canvas.Draw(Shapes.PineTree, 27, groundY - Shapes.PineTree.Height);
        canvas.Draw(Shapes.PineTree, 52, groundY - Shapes.PineTree.Height);
        canvas.Draw(Shapes.CreateGround(_width), 0, groundY);

        Console.Clear();
        canvas.Print();
        Console.WriteLine("Press any key to return to engine scene...");
        Console.ReadKey(true);
    }
}
