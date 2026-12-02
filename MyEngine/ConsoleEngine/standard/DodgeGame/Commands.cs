using ConsoleEngine;

// 플레이어를 dx칸 옮기는 명령. 어느 키에 묶일지는 모른다. (v0.4.0, v0.5.0부터 PlayScene 대상)
class MoveCommand : ICommand
{
    private readonly PlayScene _scene;
    private readonly int _dx;

    public MoveCommand(PlayScene scene, int dx)
    {
        _scene = scene;
        _dx = dx;
    }

    public void Execute()
    {
        _scene.MovePlayer(_dx);
    }
}