using ConsoleEngine;
using PocketMonConsole;

var game = new SceneGame(55, 20, new TitleScene());
game.ShowStats = true;
game.Run();
